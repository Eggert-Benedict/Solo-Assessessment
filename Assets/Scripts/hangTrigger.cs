using UnityEngine;

public class hangTrigger : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerControls>().hangChoice = true;
            other.gameObject.GetComponent<PlayerControls>().currentHang = true;
            other.gameObject.GetComponent<PlayerControls>().hangCheck = true;
        }
    }
}
