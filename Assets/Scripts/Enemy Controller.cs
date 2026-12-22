using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal ;
using UnityEngine.SceneManagement;

//This script is adapted and learned from the tutorial: https://www.youtube.com/watch?v=l8ADGZTwhmk 
//Any code that is not mine, I have taken measures to learn how it works and so will still be commented.
using System.Collections;
public class EnemyController : MonoBehaviour
{
    //Similarly to the playerController, this script uses Enums for a rudimentary state machine, this time with only two states.
    private enum EnemyState
    {
        Patrolling,
        Following
    }

    //Variables that will be disabled/Changed on a GameOver
    [SerializeField] private GameObject postProcessor;

    [SerializeField] private GameObject notepad;
    [SerializeField] private GameObject recording;
    [SerializeField] private GameObject text;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject miniMap;

    //Chase Variables
    [SerializeField] private Volume Volume;
    [SerializeField] private Vignette vignette;
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolWaitTime = 0.25f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayerTime = 3f;

    private NavMeshAgent agent;
    private int currentPatrolIndex;
    private bool isWaiting;
    private EnemyState state = EnemyState.Patrolling;
    private float timeSinceLostPlayer;

    private void Patrol()
    {
        //Will only patrol if the enemy is not waiting
        if (isWaiting)
        {
            return;
        }
        //Once it gets to the position it will wait at the PatrolPoint for the determined number of seconds.
        if(!agent.pathPending && agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    //Once the enemy touches the player, it will wait for 3 seconds before loading the EndMenu scene
    private IEnumerator LoadGameOverScreen()
    {
        yield return new WaitForSeconds(3.0f);
        Debug.Log("END");
        SceneManager.LoadScene("EndMenu");
    }

    private void OnCollisionEnter(Collision other)
    {
        //This determines when the player is caught, and it disables the canvas until the scene is reloaded.
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("TAKEN");
            notepad.SetActive(false);
            recording.SetActive(false);
            text.SetActive(false);
            gameOver.SetActive(true);
            miniMap.SetActive(false);
            StartCoroutine(LoadGameOverScreen());
        }
    }

    //Once the enemy arrives at a patrolPoint, it will pause for the amount of time stored in patrolWaitTime
    private IEnumerator WaitAtPatrolPoint()
    {
        isWaiting = true;
        agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);
        agent.isStopped = false;
        GoToNextPatrolPoint();
        isWaiting = false;
    }


    private void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0)
        {
            return;
        }
        //Will randomise which patrol point to go to, and will direct the enemy to make its way to whatever is randomised.
        int randomIndex = Random.Range(0, 378);
        //Debug.Log(currentPatrolIndex);
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        currentPatrolIndex = (randomIndex) % patrolPoints.Length;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

    }

    private void Start()
    {
        Volume = postProcessor.GetComponent<Volume>();
        GoToNextPatrolPoint();
    }

    //The functions that check whether the enemy can enter the chasing state
    private bool CanSeePlayer()
    {
        return IsFacingPlayer() && HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }

        return true;
    }

    private void FollowPlayer()
    {
        agent.SetDestination(player.position);
    }



    void Update()
    {
        var distanceToPlayer = Vector3.Distance(player.position, transform.position);

        switch (state)
        {
            case EnemyState.Patrolling:
                {
                    Patrol();
                    if (distanceToPlayer <= detectionRange && CanSeePlayer())
                    {
                        state = EnemyState.Following;
                    }
                    break;
                }
            case EnemyState.Following:
                {
                    //Speeds up enemy when chasing
                    agent.speed = 1.25f;
                    //Sources that supported the learning of the code to set a Vignette
                    //https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@10.0/manual/Volumes-API.html
                    //https://stackoverflow.com/questions/72741478/how-to-access-things-in-postproccessing-from-scripts
                    //When chasing, the post processing has a vignette applied
                    Volume.profile.TryGet<Vignette>(out vignette);
                    vignette.intensity.value = 0.5f;
                    FollowPlayer();
                    if (!CanSeePlayer())
                    {
                        //Counts down the amount of time needed for the enemy to lose sight, once it meets that time, it returns to patroling.
                        timeSinceLostPlayer += Time.deltaTime;
                        if(timeSinceLostPlayer >= losePlayerTime)
                        {
                            state = EnemyState.Patrolling;
                            vignette.intensity.value = 0.25f;
                            agent.speed = 1.0f;
                            GoToNextPatrolPoint();
                        }
                    } else
                    {
                        timeSinceLostPlayer = 0f;
                    }
                    break;
                }

        }
        
    }
}
