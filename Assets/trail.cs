
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseTrail : MonoBehaviour
{
    public Camera cam;

    void Update()
    {
        Vector3 mouse = Mouse.current.position.ReadValue();

        mouse.z = -cam.transform.position.z;

        Vector3 position = cam.ScreenToWorldPoint(mouse);

        transform.position = position;
    }
}
