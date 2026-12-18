using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class score : MonoBehaviour
{
    public int trackScore;
    //https://discussions.unity.com/t/how-to-display-a-variable-value-on-screen/558474/2
    public TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trackScore = 0;
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = trackScore.ToString();
    }
}
