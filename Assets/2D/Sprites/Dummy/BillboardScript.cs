using UnityEngine;

public class BillboardScript : MonoBehaviour
{
    void Update()
    {
        Camera mainCamera = Camera.main;
        transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane((transform.position - mainCamera.transform.position), Vector3.up), Vector3.up);
    }
}
