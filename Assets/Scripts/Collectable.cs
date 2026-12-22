using UnityEngine;

public class Collectable : MonoBehaviour
{
    //The GameObject scoreKeeper holds and displays the players current score, but as the collectable script is assigned in a prefab, it cannot be directly assigned in the inspector of anoother scene
    public GameObject scoreKeeper;

    void Start()
    {
        //To solve this it is assigned in the start function, as on load the script and gameObject will be in the same scene.
        scoreKeeper = GameObject.Find("ScoreKeeper");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //When the player touches the collectable, the collectable is disabled and the trackScore variable is increased by one
            gameObject.SetActive(false);
            scoreKeeper.GetComponent<score>().trackScore += 1;
        } else
        {
            other.gameObject.SetActive(false);
        }
    }
}
