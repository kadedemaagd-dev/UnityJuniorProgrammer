using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    //Movement tuning (editable in inspector)
    public float speed = 5.0f;
    public float turnSpeed;
    // Input System action exposed in Insepector for binding (WASD/Arrow Keys)
    public InputAction moveAction;
    // Currwnt input value (x = left/right, y = forward/back), kept private for internal use

    private Vector2 moveInput;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Enable the MoveAction so it starts reading input
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read the 2D vector from the MoveAction (x: horizontal, y:vertical)
        moveInput = moveAction.ReadValue<Vector2>();


        //Move the vehicle forward/back along local z using component
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
        
        // Rotate around local Y (yaw) using the x component
        transform.Rotate(Vector3.up, Time.deltaTime * speed * moveInput.x);


       
    }
}
