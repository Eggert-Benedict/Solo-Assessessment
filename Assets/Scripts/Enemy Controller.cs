using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal ;
using UnityEngine.SceneManagement;

//using UnityEngine.Rendering.PostProcessing;
using System.Collections;
public class EnemyController : MonoBehaviour
{
    private enum EnemyState
    {
        Patrolling,
        Following
    }

    //https://www.youtube.com/watch?v=l8ADGZTwhmk
    [SerializeField] private GameObject postProcessor;

    [SerializeField] private GameObject notepad;
    [SerializeField] private GameObject recording;
    [SerializeField] private GameObject text;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject miniMap;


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
        if (isWaiting)
        {
            return;
        }
        if(!agent.pathPending && agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator LoadGameOverScreen()
    {
        yield return new WaitForSeconds(3.0f);
        Debug.Log("END");
        SceneManager.LoadScene("EndMenu");
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("TAKEN");
            notepad.SetActive(false);
            recording.SetActive(false);
            text.SetActive(false);
            gameOver.SetActive(true);
            miniMap.SetActive(false);
            //Time.timeScale = 0.0f;
            StartCoroutine(LoadGameOverScreen());
        }
    }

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


    // Update is called once per frame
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
                    agent.speed = 1.25f;
                    Volume.profile.TryGet<Vignette>(out vignette);
                    vignette.intensity.value = 0.5f;
                    FollowPlayer();
                    if (!CanSeePlayer())
                    {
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
