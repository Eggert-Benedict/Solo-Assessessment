using UnityEngine;
using UnityEngine.InputSystem;

public class menuController : MonoBehaviour
{
    public float sensitivityX;
    public float sensitivityY;

    //public Transform orientation;

    float xRotation;
    float yRotation;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //https://www.bing.com/videos/riverview/relatedvideo?pglt=2083&q=first+person+movement+unity&cvid=b2dad59d1eba4d1ca9ace7d6b3b016f3&gs_lcrp=EgRlZGdlKgcIABAAGPkHMgcIABAAGPkHMgYIARBFGDkyBggCEAAYQDIGCAMQABhAMgYIBBAAGEAyBggFEAAYQDIGCAYQABhAMgYIBxAAGEAyBggIEAAYQDIICAkQ6QcY_FXSAQg1NjA5ajBqN6gCALACAA&adppc=EDGEINJP&PC=ACTS&ru=%2fsearch%3fpglt%3d2083%26q%3dfirst%2bperson%2bmovement%2bunity%26cvid%3db2dad59d1eba4d1ca9ace7d6b3b016f3%26gs_lcrp%3dEgRlZGdlKgcIABAAGPkHMgcIABAAGPkHMgYIARBFGDkyBggCEAAYQDIGCAMQABhAMgYIBBAAGEAyBggFEAAYQDIGCAYQABhAMgYIBxAAGEAyBggIEAAYQDIICAkQ6QcY_FXSAQg1NjA5ajBqN6gCALACAA%26FORM%3dANNAB1%26adppc%3dEDGEINJP%26PC%3dACTS&mmscn=vwrc&mid=1612B4BF13CD900F2A911612B4BF13CD900F2A91&FORM=WRVORC&ntb=1&msockid=c09addc0f7e211f1ab4b25f4e673580c
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensitivityX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensitivityY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        //transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        //orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }
    
}
