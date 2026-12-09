using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private float currentSpeed;
    private float maxSpeed = 455f;
    private float targetSpeed = 450f;
    private float acceleration = 0.045f;
    private float velocity = 0f;

    public GameObject faintPrism;

    // Update is called once per frame
    void Update()
    {
        if (Pointer.current.press.isPressed)
        {
            if (Pointer.current.position.ReadValue().x < Screen.width / 2)
            {
                targetSpeed = maxSpeed;
            }
            else
            {
                targetSpeed = -maxSpeed;
            }
        }
        else
        {
            targetSpeed = 0;
        }
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref velocity, acceleration);
        
        gameObject.transform.Rotate(Vector3.back, currentSpeed * Time.deltaTime);
        faintPrism.transform.Rotate(Vector3.forward, currentSpeed/80 * Time.deltaTime);
    }
}
