using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerControls : MonoBehaviour
// This large piece of code used several sources to help create it, these sources are linked below, and also around certain pieces of code
// These sources were used in my researching:
//https://www.geeksforgeeks.org/c-sharp/state-machines-in-unity/
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/manual/RespondingToActions.html
//https://stackoverflow.com/questions/69691268/rigidbody-addforce-dont-make-my-player-jump-at-the-same-height-everytime-in-u
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/RespondingToActions.html
//https://discussions.unity.com/t/wasd-with-inputsystem/943982/6
//https://www.reddit.com/r/Unity3D/comments/mdnv61/stop_every_object_except_player/?captcha=1

{
    /*  public InputAction moveA;
        public InputAction jumpA;
        public InputAction sprintA;
        public InputAction pauseA; */
    public float speed;
    public float tempSpeed;

    public float groundDrag;

    //Pieces of code regarding playerMovement was found and adapted from the video: https://www.youtube.com/watch?v=f473C43s8nE&source_ve_path=MjM4NTE&embeds_referring_euri=https%3A%2F%2Fwww.bing.com%2F&embeds_referring_origin=https%3A%2F%2Fwww.bing.com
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

    //The State machine has four states, however in game, Hanging is never used.
    enum State
    {
        STANDING,
        MOVING,
        JUMPING,
        HANGING
    };
    State currentState;


    void Start()
    {

        pauseState = false;
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        // Originally, the playerControls script used the new input system, however in development due to the game that I attempted to code, I had to switch to the old input system. Despite this
        //the original code has been kept in the veent I wish to revert it in the future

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

    //The onCollisionEnter function is used to update boolean checks to see if the player can jump or hang (UNUSED) 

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
        //Depending on player input the current state is changed. 
        if (Input.GetKey("w") || Input.GetKey("a") || Input.GetKey("s") || Input.GetKey("d"))
        {
            currentState = State.MOVING;
        }
        if (Input.GetKey("space") && jumpCheck == true)
        {
            currentState = State.JUMPING;
        }

    }
    void Moving()
    {
        //This is the sprint check, if left shift is pressed, the players speed increases.
        if (Input.GetKey(KeyCode.LeftShift))
        {
            tempSpeed = speed;
            speed += 1.0f;
        }

        // The below code was adapted from the following tutorial video https://www.youtube.com/watch?v=f473C43s8nE&source_ve_path=MjM4NTE&embeds_referring_euri=https%3A%2F%2Fwww.bing.com%2F&embeds_referring_origin=https%3A%2F%2Fwww.bing.com
        ////--------------------------------------------------------------------------------------------\\\\
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        rb.AddForce(moveDirection.normalized * speed * 1f, ForceMode.Force);
        ////--------------------------------------------------------------------------------------------\\\\
        speed = tempSpeed;
        
        if (Input.GetKey("space") && jumpCheck == true)
        {
            currentState = State.JUMPING;
        }
        else if (!Input.GetKey("w") && !Input.GetKey("a") && !Input.GetKey("s") && !Input.GetKey("d"))
        {
            currentState = State.STANDING;
        }

    }
    void Jumping()
    {
        rb.AddForce(Vector3.up * jumping, ForceMode.Impulse);
        doubleJump -= 1;
        jumpCheck = false;
        currentState = State.STANDING;

    }


    //Pause to Hang is the unused coroutine that was used (and can still be used) to integrate the hanging mechanic.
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
            Debug.Log(currentHang);
            Debug.Log(hangCheck);
            Debug.Log(hangCounter);
            StartCoroutine(PauseToHang());
        }
        else if (currentHang == false && hangCheck == false && hangCounter == 1)
        {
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
            Debug.Log(currentHang);
            Debug.Log(hangCheck);
            Debug.Log(hangCounter);
            currentHang = true;
            hangCheck = false;
            currentState = State.STANDING;
        }


    }
    void Update()
    {
        //The integration of raycasting and linear drag was also found in the video: https://www.youtube.com/watch?v=f473C43s8nE&source_ve_path=MjM4NTE&embeds_referring_euri=https%3A%2F%2Fwww.bing.com%2F&embeds_referring_origin=https%3A%2F%2Fwww.bing.com
        if (Input.GetKey(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu");
        }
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

        //This switch statement is used to control the state machine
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
