using UnityEngine;
using System.Collections;
public class SphereTest : MonoBehaviour
{
    public Rigidbody rb;
    public GameObject player;
    //public pauseTrigger = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }
    public void TriggerPause()
    {
        StartCoroutine(PauseRoutine());
    }

    public IEnumerator PauseRoutine()
    {
        Debug.Log("Object is pausing...");
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        // This is the core of unity how to pause an object for a period o time
        yield return new WaitForSeconds(3.0f);
        Debug.Log("Object is active again!");
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;

    }

    void Update()
    {
        //pauseTrigger = player.GetComponent<PlayerController>
    }

}
