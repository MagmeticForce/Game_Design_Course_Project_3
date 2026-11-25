using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    [SerializeField] private InputActionReference moveForwardInputAction;
    [SerializeField] private InputActionReference moveBackwardInputAction;
    [SerializeField] private InputActionReference moveLeftInputAction;
    [SerializeField] private InputActionReference moveRightInputAction;

    [SerializeField] private InputActionReference attackInputAction;

    [SerializeField] private InputActionReference placeAction;

    private bool attackActionIsRequested = false;
    private bool placeActionIsRequested = false;

    private Vector3 velocity = new Vector3(0f, 0f, 0f);
    private float initialJumpStrength = 30.0f;
    private float jumpVerticalDeceleration = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpInputAction.action.WasPressedThisFrame()) { jumpActionIsRequested = true; }
    }

    // FixedUpdate is called once every 50 seconds, regardless of frame rate
    void FixedUpdate() {
        if (moveForwardInputAction.action.IsPressed())
        {
            Debug.Log($"moveForward input action: {moveForwardInputAction.action.ReadValue<float>()}");
            // modify velocity (they are moved by it in this function after all the input logic)
        }
        if (moveBackwardInputAction.action.IsPressed())
        {
            Debug.Log($"moveBackward input action: {moveBackwardInputAction.action.ReadValue<float>()}");
            // modify velocity (they are moved by it in this function after all the input logic)
        }
        if (moveLeftInputAction.action.IsPressed())
        {
            Debug.Log($"moveLeft input action: {moveLeftInputAction.action.ReadValue<float>()}");
            // modify velocity (they are moved by it in this function after all the input logic)
        }
        if (moveRightInputAction.action.IsPressed())
        {
            Debug.Log($"moveRight input action: {moveRightInputAction.action.ReadValue<float>()}");
            // modify velocity (they are moved by it in this function after all the input logic)
        }

        // move player by velocity

    }

    private void OnTriggerEnter(Collider otherObject) {
        if (otherObject.CompareTag("Block"))
        {
            // Debug.Log($"Touching block!");
        }
    }
}
