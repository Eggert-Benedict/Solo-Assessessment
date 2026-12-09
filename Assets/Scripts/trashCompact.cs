using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class trashCompact : MonoBehaviour
{
    private Rigidbody rb;
    public float slamming;
    public float rising;
    public bool isRising = false;
    public bool enabled = true;
    Vector3 start = new Vector3(37.2f, 10.2f, -0.7f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

 
    public IEnumerator highWait()
    {
        Debug.Log("High Wait");
        isRising = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        yield return new WaitForSeconds(7.0f);
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
        enabled = true;
    }

    public IEnumerator PauseSlam()
    {
        enabled = false;
        Debug.Log("paused");
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        yield return new WaitForSeconds(6.0f);
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX |  RigidbodyConstraints.FreezePositionZ;
        isRising = true;
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name == "Player")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("slamObject") && enabled == true)
        {
            Debug.Log("Entered");
            StartCoroutine(PauseSlam());

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (enabled)
        {
            rb.AddForce(Vector3.down * slamming, ForceMode.Impulse);
        } else if (!enabled && isRising)
        {
            if (transform.position.y >= start.y)
            {
                rb.useGravity = true;
                StartCoroutine(highWait());
            } else
            {
                rb.useGravity = false;
                transform.Translate(0.0f, 0.005f, 0.0f);
            }
                
            
        }
    }
}
