using UnityEngine;

public class MapCam : MonoBehaviour
{
    public Transform cameraPosition;
    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3 (cameraPosition.position.x, 10.0f, cameraPosition.position.z);
    }
}
