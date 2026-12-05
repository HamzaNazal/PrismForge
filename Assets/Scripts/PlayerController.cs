using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;

    // Update is called once per frame
    void Update()
    {
        if (Pointer.current.press.isPressed)
        {
            if (Pointer.current.position.ReadValue().x < Screen.width / 2)
            {
                gameObject.transform.Rotate(Vector3.forward, speed * Time.deltaTime);
            }
            else
            {
                gameObject.transform.Rotate(Vector3.back, speed * Time.deltaTime);
            }
        }

    }
}
