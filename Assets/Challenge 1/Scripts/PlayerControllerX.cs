using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed = 15.0f;
    public float rotationSpeed = 50.0f;
    private float verticalInput;

    void Update()
    {
        // get the user's vertical input (up/down arrows of W/S)
        verticalInput = Input.GetAxis("Vertical");

        // move the plane forward at a manageable speed
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // tilt the plane up/down ONLY if input is pressed
        if (verticalInput != 0)
        {
            transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime * verticalInput);
        }
    }
}
