using UnityEngine;
using UnityEngine.InputSystem;

public class DroneCamera : MonoBehaviour
{
    [Header("Camera Settings")] [SerializeField]
    private Camera _camera;

    private void Update()
    {
        if (Keyboard.current.leftShiftKey.isPressed)
        {
            transform.Translate(0, -3 * Time.deltaTime, 0);
        }

        if (Keyboard.current.rightShiftKey.isPressed)
        {
            transform.Translate(0, 3 * Time.deltaTime, 0);
        }

        Vector2 mouseAxis = Mouse.current.delta.value;
        Vector3 angle = transform.eulerAngles;
        angle.x += -mouseAxis.y * Time.deltaTime;
        angle.y += mouseAxis.x * Time.deltaTime;
        transform.eulerAngles = angle;
    }

    public BoxelBlock GetBlockAt()
    {
        var rayOrigin = _camera.transform.position;
        var rayDirection = _camera.transform.forward;
        var rayDistance = 10f;

        BoxelBlock getBlock = null;

        if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, rayDistance, 0))
        {
            

            Debug.Log($"ヒット: {hit.collider.gameObject.name}, 距離: {hit.distance:F2}");
        }

        
        return null;
    }
}