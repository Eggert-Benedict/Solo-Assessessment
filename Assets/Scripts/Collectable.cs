using UnityEngine;

public class Collectable : MonoBehaviour
{
    public GameObject scoreKeeper;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreKeeper = GameObject.Find("ScoreKeeper");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameObject.SetActive(false);
            scoreKeeper.GetComponent<score>().trackScore += 1;
        } else
        {
            other.gameObject.SetActive(false);
        }
    }
}
