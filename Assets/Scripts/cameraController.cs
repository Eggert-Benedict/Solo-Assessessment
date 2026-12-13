using UnityEngine;
using UnityEngine.InputSystem;

public class cameraController : MonoBehaviour
{
    private Vector3 difference;
    public GameObject player;
    private Vector3 startPos;
    public InputAction lookL;
    public InputAction lookR;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        difference = transform.position - player.transform.position;
        lookL = InputSystem.actions.FindAction("LookLeft");
        lookR = InputSystem.actions.FindAction("LookRight");
    }

    // Update is called once per frame
    void Update()
    {
        startPos = player.transform.position + difference;
        transform.position = startPos;
        if(lookL.WasPressedThisFrame())
        {
            player.transform.Rotate(0.0f, -90.0f, 0.0f);
            transform.Rotate(0.0f, -90.0f, 0.0f);
        } 
        if (lookR.WasPressedThisFrame())
        {
            transform.Rotate(0.0f, 90.0f, 0.0f);
            player.transform.Rotate(0.0f, -90.0f, 0.0f);
        }
    }
    
}
