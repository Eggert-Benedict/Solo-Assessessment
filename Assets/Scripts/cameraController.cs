using UnityEngine;
using UnityEngine.InputSystem;

//This camera controller was code taken through the following linked tutorial: https://www.youtube.com/watch?v=f473C43s8nE
//This code is not my own, however I used the tutorial to learn how the code works, and explanations can be found in the comments.
public class cameraController : MonoBehaviour
{
    //Public sensitivity is set in the inspector for testing purposes, this determines how fast the camera turns based on mouse movements.
    public float sensitivityX;
    public float sensitivityY;

    //The orientation gameObject is set in the inspector through the gameObject found in the playerTotal gameObject, this changes where the player is looking and facing.
    public Transform orientation;

    float xRotation;
    float yRotation;



    void Start()
    {
        //This locks the cursor to the middle of the screen, to unlock it the lockState can be set to CursorLockMode.None; and the cursor.visible can be set to true.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    void Update()
    {
        //The Input.GetAxisRaw uses the old input system, originally the other pieces of code worked with the new input system, but I was too unfamiliar with the new systen to make a first person camera,
        //with the help of this tutorial the code was combined with my playerController script to create a working system in the old input system. 
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensitivityX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensitivityY;

        yRotation += mouseX;
        xRotation -= mouseY;
        //Locks the camera so that the player can't move the xAxis be
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }
    
}
