using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{

    [SerializeField] private InputActionReference moveForwardInputAction;
    [SerializeField] private InputActionReference moveBackwardInputAction;
    [SerializeField] private InputActionReference moveLeftInputAction;
    [SerializeField] private InputActionReference moveRightInputAction;

    [SerializeField] private InputActionReference lookInputAction;

    [SerializeField] private InputActionReference attackInputAction;

    [SerializeField] private InputActionReference placeAction;

    [SerializeField] private Camera camera;

    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text durabilityText;
    [SerializeField] private TMP_Text inventoryText;

    private bool attackActionIsRequested = false;
    private bool placeActionIsRequested = false;

    private float speed = 2.0f;
    private float initialJumpStrength = 30.0f;
    private float jumpVerticalDeceleration = 1.0f;

    private float lookRotationSpeed = 60.0f;

    private Rigidbody rigidBodyComponent;

    private float blockSelectorDistanceFromCamera = 2.0f;

    private float lookPitch = 0.0f;

    private BlockSelector blockSelector;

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

        if (!blockSelector)
        {
            Debug.Log("Attempting block selector retrieval!");
            blockSelector = FindAnyObjectByType<BlockSelector>();
        }
        // Time.deltaTime

        Vector2 changeInMousePosition = lookInputAction.action.ReadValue<Vector2>();
        transform.Rotate(Vector3.up, changeInMousePosition.x * lookRotationSpeed * Time.deltaTime, Space.World);

        if (camera)
        {
            // look vertically
            lookPitch += -changeInMousePosition.y * lookRotationSpeed * Time.deltaTime;
            lookPitch = Mathf.Clamp(lookPitch, -90f, 90f);
            camera.transform.localRotation = Quaternion.Euler(lookPitch, camera.transform.localRotation.y, camera.transform.localRotation.z);

            //Debug.Log($"change in y: {changeInMousePosition.y}");
            //Debug.Log($"lookPitch: {lookPitch}");
        }
        else { Debug.Log("Player.gd: camera invalid!"); }

        if (blockSelector && camera)
        {
            // Move the blockSelector, snapping it to the nearest block space
            Vector3 unsnappedPosition = camera.transform.position + (camera.transform.forward * 2.0f);
            blockSelector.transform.position = new Vector3(GetNearestIncrement(unsnappedPosition.x), GetNearestIncrement(unsnappedPosition.y), GetNearestIncrement(unsnappedPosition.z));
            //Debug.Log($"player transform position: {transform.position}");
            //Debug.Log($"camera.transform.position: {camera.transform.position}");
            //Debug.Log($"Camera.transform.forward: {camera.transform.forward}");
            //Debug.Log($"Block selector pos: {blockSelector.transform.position}");
            //Debug.Log($"#############################");
        }

        //healthText.text = "_";
        //durabilityText.text = "_";
        //inventoryText.text = "_";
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

    private float GetNearestIncrement(float valueInput)
    {
        // "5 or more, let it soar. 4 of less, let it rest."
        float decimalPartOfValue = valueInput - Mathf.Floor(valueInput);
        if (decimalPartOfValue >= 0.5) { return Mathf.Ceil(valueInput); }
        else { return Mathf.Floor(valueInput); }
    }
}
