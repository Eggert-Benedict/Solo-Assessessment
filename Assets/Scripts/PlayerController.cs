using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
// things that helped me code this:
//https://www.geeksforgeeks.org/c-sharp/state-machines-in-unity/
//https://r4.vlebooks.com/EpubReader?ean=1780990582915
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/manual/RespondingToActions.html
//https://stackoverflow.com/questions/69691268/rigidbody-addforce-dont-make-my-player-jump-at-the-same-height-everytime-in-u
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/RespondingToActions.html
//https://discussions.unity.com/t/wasd-with-inputsystem/943982/6
//https://www.reddit.com/r/Unity3D/comments/mdnv61/stop_every_object_except_player/?captcha=1
public class PlayerController : MonoBehaviour
{
    public InputAction moveA;
    public InputAction jumpA;
    public InputAction sprintA;
    public InputAction pauseA;
    private Rigidbody rb;
    private GameObject pause;
    public float jumping;
    public bool jumpCheck;
    public int doubleJump;
    public float speed;
    public float tempSpeed;
    public Vector2 moveValue;
    public bool pauseState;
    public bool hangChoice = false;
    public bool inWall = false;
    public bool hangCheck = false;
    public bool currentHang = false;
    public int hangCounter = 0;
    enum State
    {
        STANDING,
        MOVING, 
        JUMPING,
        HANGING
    };
    State currentState;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        pauseState = false;
        rb = GetComponent<Rigidbody>();
        moveA = InputSystem.actions.FindAction("Move");
        jumpA = InputSystem.actions.FindAction("Jump");
        sprintA = InputSystem.actions.FindAction("Sprint");
        pauseA = InputSystem.actions.FindAction("Pause");
        currentState = State.STANDING;
        tempSpeed = speed;
        pause = GameObject.Find("Sphere (1)");

    }
        
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("floorObject"))
        {
            jumpCheck = true;
            hangCheck = true;
            doubleJump = 2;
            if (currentHang == false) {
                hangCounter = 1;
            }
        }
        if (other.gameObject.CompareTag("Wall"))
        {

        }
    }
   

    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("floorObject"))
        {
  
            jumpCheck = false;
        }
        if (other.gameObject.CompareTag("Wall"))
        {

        }
    }
    void Standing()
    {
        currentHang = false;
        moveValue = moveA.ReadValue<Vector2>();
        if (moveValue != new Vector2 (0f,0f))
        {
            currentState = State.MOVING;
        }
        //idle anim here
        if (jumpA.WasPressedThisFrame() && (jumpCheck == true || doubleJump > 0))
        {
            currentState = State.JUMPING;
        }
        if (pauseA.WasPressedThisFrame())
        {
            pause.GetComponent<SphereTest>().TriggerPause();
        } 
    }
    void Moving()
    {
        //https://discussions.unity.com/t/wasd-with-inputsystem/943982/6
        if(sprintA.IsPressed())
        {
            tempSpeed = speed;
            speed += 3.0f;
        }
        Vector2 tempVect = moveValue * (Time.unscaledDeltaTime * speed);
        if (!inWall)
        {
            rb.AddForce(new Vector3(tempVect.x * 1.5f, 0.0f, tempVect.y * 1.5f), ForceMode.Impulse);
        }
        speed = tempSpeed;
        moveValue = moveA.ReadValue<Vector2>();
        if (jumpA.WasPressedThisFrame() && (jumpCheck == true || doubleJump > 0))
        {
            currentState = State.JUMPING;
        }
        else if (moveValue == new Vector2(0.0f, 0.0f))
        {
            currentState = State.STANDING;
        }
        if (pauseA.WasPressedThisFrame())
        {
            if (pauseState == false)
            {
                pause.GetComponent<SphereTest>().TriggerPause();
            }
        }
    }
    void Jumping()
    {
        rb.AddForce(Vector3.up * jumping, ForceMode.Impulse);
        if (pauseA.WasPressedThisFrame())
        {
            pause.GetComponent<SphereTest>().TriggerPause();
        }
        doubleJump -= 1;
        jumpCheck = false;
        currentState = State.STANDING;

    }

    public IEnumerator PauseToHang()
    {
        if (currentHang == true && hangCheck == true)
        {
            rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
            if (jumpA.WasPressedThisFrame())
            {
                currentHang = false;
                hangCheck = false;
                rb.constraints = RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
                yield break;
            }
        }
        yield break;
    }
    void Hanging()
    {
        if (currentHang == true && hangCheck == true && hangCounter == 1)
        {
            Debug.Log("ONE");
            Debug.Log(currentHang);
            Debug.Log(hangCheck);
            Debug.Log(hangCounter);
            StartCoroutine(PauseToHang());
        } else if (currentHang == false && hangCheck == false && hangCounter == 1)
        {
            Debug.Log("THREE");
            Debug.Log(currentHang);
            Debug.Log(hangCheck);
            Debug.Log(hangCounter);
            hangCounter = 0;
            jumpCheck = true;
            hangChoice = false;
            currentState = State.JUMPING;
        } else
        {
            Debug.Log("TWO");
            Debug.Log(currentHang);
            Debug.Log(hangCheck);
            Debug.Log(hangCounter);
            currentHang = true;
            hangCheck = false;
            currentState = State.STANDING;
        }
 

    }
    // Update is called once per frame
    void Update()
    {

        if (hangChoice == true && hangCheck == true )
        {
            currentState = State.HANGING;
        }
        switch (currentState)
        {
            case State.STANDING:
                Standing();
                break;
            case State.JUMPING:
                Jumping();
                break;

            case State.MOVING:
                Moving();
                break;
            case State.HANGING:
                Hanging();
                break;
                
        }
    }
}
