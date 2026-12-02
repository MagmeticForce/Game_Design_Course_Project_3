using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    [SerializeField] private InputActionReference moveForwardInputAction;
    [SerializeField] private InputActionReference moveBackwardInputAction;
    [SerializeField] private InputActionReference moveLeftInputAction;
    [SerializeField] private InputActionReference moveRightInputAction;

    [SerializeField] private InputActionReference lookInputAction;

    [SerializeField] private InputActionReference attackInputAction;

    [SerializeField] private InputActionReference placeAction;

    [SerializeField] LayerMask lineOfSightHitLayers;

    [SerializeField] private BlockSelector blockSelector;

    private bool attackActionIsRequested = false;
    private bool placeActionIsRequested = false;

    private float speed = 10.0f;
    private float initialJumpStrength = 30.0f;
    private float jumpVerticalDeceleration = 1.0f;

    private float lookRotationSpeed = 60.0f;

    private Rigidbody rigidBodyComponent;

    private float lineOfSightMaxDistance;

    private Block blockThatWasLookedAtInPreviousFrame;

 

    void Awake() 
    {
        rigidBodyComponent = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Time.deltaTime

        Vector2 changeInMousePosition = lookInputAction.action.ReadValue<Vector2>();
        transform.Rotate(Vector3.up, changeInMousePosition.x * lookRotationSpeed * Time.deltaTime, Space.World);


        //////////////////// Determine which block the player is currently looking at

        // Create ray starting at current position and pointing forward
        Ray lineOfSight = new Ray(transform.position, transform.forward);

        // Draw the ray in the editor
        Debug.DrawRay(lineOfSight.origin, lineOfSight.direction * lineOfSightMaxDistance, Color.red);

        // Do things if the ray/lineOfSight hits something
        if (Physics.Raycast(lineOfSight, out RaycastHit hitInfo, lineOfSightMaxDistance, lineOfSightHitLayers) /* successfully hits something */)
        {
            if (hitInfo.collider.CompareTag("Block"))
            {
                Block colliderAsBlock = hitInfo.collider.GetComponentInParent<Block>();
                if (colliderAsBlock != null)
                {
                    colliderAsBlock.isBeingLookedAtByPlayer = true;
                    if (colliderAsBlock != blockThatWasLookedAtInPreviousFrame)
                    { blockThatWasLookedAtInPreviousFrame.isBeingLookedAtByPlayer = false; }

                    // Now that we're done doing things with the looked-at block, prepare for next time
                    // we do things with the looked at block (which is next frame)
                    blockThatWasLookedAtInPreviousFrame = colliderAsBlock;
                }
                else { Debug.Log("Failed to get ray collider as block!"); }
            }
            else { Debug.Log("Block not hit!"); }
        }

        if (blockSelector)
        { 
            
        }
    }

    // FixedUpdate is called once every 50 seconds, regardless of frame rate
    void FixedUpdate() {

        // move player by velocity
        float forwardAmount = moveForwardInputAction.action.ReadValue<float>() - moveBackwardInputAction.action.ReadValue<float>();
        float rightAmount = moveRightInputAction.action.ReadValue<float>() - moveLeftInputAction.action.ReadValue<float>();

        transform.position += transform.forward * forwardAmount * speed * Time.deltaTime;
        transform.position += transform.right * rightAmount * speed * Time.deltaTime;

        // Prevent player from falling over since they are a physics-influenced RigidBody
        Vector3 currentRotationEuler = transform.eulerAngles;
        currentRotationEuler.x = 0.0f;
        currentRotationEuler.z = 0.0f;
        transform.rotation = Quaternion.Euler(currentRotationEuler);

        // Prevent player from spinning horizintally as well
        if (rigidBodyComponent) { rigidBodyComponent.linearVelocity = new Vector3(0.0f, rigidBodyComponent.linearVelocity.y, 0.0f); }
        else { Debug.Log("Could not get RigidBody component!"); }
    }

    private void OnTriggerEnter(Collider otherObject) {
        // Hop on top of blocks if needed
        if (otherObject.CompareTag("Block"))
        {
            Vector3 otherObjectPosition = otherObject.transform.position;

            if (transform.position.y >= otherObjectPosition.y - 0.5 && transform.position.y <= otherObjectPosition.y + 0.5)
            {
                Block otherObjectAsBlock = otherObject.GetComponentInParent<Block>();
                if (otherObjectAsBlock != null)
                {
                    if (!otherObjectAsBlock.objectExistsAbove) { 
                        transform.position = new Vector3(transform.position.x, otherObjectPosition.y + 0.75f, transform.position.z);
                        transform.position += transform.forward * 0.1f;
                    }
                }
                else { Debug.Log($"{this}: could not get block!"); }
            }
        }
    }
}
