using UnityEngine;

public class moveMap : MonoBehaviour
{
    public Transform cameraPosition;
    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3 (cameraPosition.position.x, 0.0f, 0.0f);
    }
}
