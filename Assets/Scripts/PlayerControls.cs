using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
// things that helped me code this:
//https://www.geeksforgeeks.org/c-sharp/state-machines-in-unity/
//https://r4.vlebooks.com/EpubReader?ean=1780990582915
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/manual/RespondingToActions.html
//https://stackoverflow.com/questions/69691268/rigidbody-addforce-dont-make-my-player-jump-at-the-same-height-everytime-in-u
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/RespondingToActions.html
//https://discussions.unity.com/t/wasd-with-inputsystem/943982/6
//https://www.reddit.com/r/Unity3D/comments/mdnv61/stop_every_object_except_player/?captcha=1
//https://www.bing.com/videos/riverview/relatedvideo?pglt=2083&q=first+person+movement+unity&cvid=b2dad59d1eba4d1ca9ace7d6b3b016f3&gs_lcrp=EgRlZGdlKgcIABAAGPkHMgcIABAAGPkHMgYIARBFGDkyBggCEAAYQDIGCAMQABhAMgYIBBAAGEAyBggFEAAYQDIGCAYQABhAMgYIBxAAGEAyBggIEAAYQDIICAkQ6QcY_FXSAQg1NjA5ajBqN6gCALACAA&adppc=EDGEINJP&PC=ACTS&ru=%2fsearch%3fpglt%3d2083%26q%3dfirst%2bperson%2bmovement%2bunity%26cvid%3db2dad59d1eba4d1ca9ace7d6b3b016f3%26gs_lcrp%3dEgRlZGdlKgcIABAAGPkHMgcIABAAGPkHMgYIARBFGDkyBggCEAAYQDIGCAMQABhAMgYIBBAAGEAyBggFEAAYQDIGCAYQABhAMgYIBxAAGEAyBggIEAAYQDIICAkQ6QcY_FXSAQg1NjA5ajBqN6gCALACAA%26FORM%3dANNAB1%26adppc%3dEDGEINJP%26PC%3dACTS&mmscn=vwrc&mid=1612B4BF13CD900F2A911612B4BF13CD900F2A91&FORM=WRVORC&ntb=1&msockid=c09addc0f7e211f1ab4b25f4e673580c
{
    /*    public InputAction moveA;
        public InputAction jumpA;
        public InputAction sprintA;
        public InputAction pauseA; */
    public float speed;
    public float tempSpeed;

    public float groundDrag;

    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;


    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    private Rigidbody rb;
    private GameObject pause;
    public float jumping;
    public bool jumpCheck;
    public int doubleJump;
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
        rb.freezeRotation = true;
        /*
        moveA = InputSystem.actions.FindAction("Move");
        jumpA = InputSystem.actions.FindAction("Jump");
        sprintA = InputSystem.actions.FindAction("Sprint");
        pauseA = InputSystem.actions.FindAction("Pause");*/
        currentState = State.STANDING;
        tempSpeed = speed;
        //pause = GameObject.Find("Sphere (1)");

    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("floorObject"))
        {
            jumpCheck = true;
            hangCheck = true;
            doubleJump = 2;
            if (currentHang == false)
            {
                hangCounter = 1;
            }
        }
    }


    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("floorObject"))
        {

            jumpCheck = false;
        }
    }

    void Standing()
    {
        currentHang = false;
        MyInput();
        if (Input.GetKey("w") || Input.GetKey("a") || Input.GetKey("s") || Input.GetKey("d"))
        {
            currentState = State.MOVING;
        }
        //idle anim here
        if (Input.GetKey("space") && jumpCheck == true)
        {
            currentState = State.JUMPING;
        }
        /*if (pauseA.WasPressedThisFrame())
        {
            pause.GetComponent<SphereTest>().TriggerPause();
        }*/
    }
    void Moving()
    {
        //https://discussions.unity.com/t/wasd-with-inputsystem/943982/6
        if (Input.GetKey(KeyCode.LeftShift))
        {
            tempSpeed = speed;
            speed += 2.0f;
        }
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        rb.AddForce(moveDirection.normalized * speed * 1f, ForceMode.Force);
        speed = tempSpeed;
        if (Input.GetKey("space") && jumpCheck == true)
        {
            currentState = State.JUMPING;
        }
        else if (!Input.GetKey("w") && !Input.GetKey("a") && !Input.GetKey("s") && !Input.GetKey("d"))
        {
            currentState = State.STANDING;
        }
        /*if (pauseA.WasPressedThisFrame())
        {
            if (pauseState == false)
            {
                pause.GetComponent<SphereTest>().TriggerPause();
            }
        }*/
    }
    void Jumping()
    {
        rb.AddForce(Vector3.up * jumping, ForceMode.Impulse);
        /*if (pauseA.WasPressedThisFrame())
        {
            pause.GetComponent<SphereTest>().TriggerPause();
        }*/
        doubleJump -= 1;
        jumpCheck = false;
        currentState = State.STANDING;

    }

    public IEnumerator PauseToHang()
    {
        if (currentHang == true && hangCheck == true)
        {
            rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
            if (Input.GetKey("space"))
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
        }
        else if (currentHang == false && hangCheck == false && hangCounter == 1)
        {
            Debug.Log("THREE");
            Debug.Log(currentHang);
            Debug.Log(hangCheck);
            Debug.Log(hangCounter);
            hangCounter = 0;
            jumpCheck = true;
            hangChoice = false;
            currentState = State.JUMPING;
        }
        else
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
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);
        MyInput();
        if (grounded)
        {
            rb.linearDamping = groundDrag;
        } else
        {
            rb.linearDamping = 0;
        }

        if (hangChoice == true && hangCheck == true)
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
