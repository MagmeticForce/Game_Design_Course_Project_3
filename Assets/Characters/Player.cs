using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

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
    [SerializeField] private TMP_Text feedbackText;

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

    private float strength = 5.0f;

    private List<List<GameObject>> inventoryBlocks; // Each iten is one or more copies of the block.
                                                    // If, for example, you have only 3 blocks of dirt
                                                    // in your inventory, then the first item is 3 copies
                                                    // of a dirt block GameObject. The inner list has all
                                                    // of the copies of that particular block, and the
                                                    // outer list contains all of the sets of copies.
    private List<int> inventoryQuantities;

    private float takeDamageTimer = 0.0f;
    private float takeDamageTimerDuration = 1.0f;
    private bool multipleOfFourExistsInInventory = false;

    public int health = 3;
    private int multipleOfFourItemsDamage = 1;

    private bool gameIsWon = false;

    private bool blockIsAlreadyPlaced = false;

    void Awake() 
    {
        rigidBodyComponent = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        inventoryBlocks = new List<List<GameObject>>();
        inventoryQuantities = new List<int>();

        if (camera) { camera.enabled = true; }
    }

    // Update is called once per frame
    void Update()
    {
        //for (int i = 0; i < inventoryBlocks.Count; i++)
        //{
        //    for (int j = 0; j < inventoryBlocks[i].Count; j++)
        //    {
        //        if (inventoryBlocks[i][j]) { Debug.Log($"Inventory block: {inventoryBlocks[i][j]}"); }
        //        else { Debug.Log("Inventory block: null"); }
        //        Debug.Log("------------");
        //    }
        //    Debug.Log("#################################");
        //}
        //Debug.Log("############################");
        //Debug.Log("############################");
        //if (blockSelector && blockSelector.selectedBlock) { Debug.Log($"selected block: {blockSelector.selectedBlock}"); }
        //else { Debug.Log($"selected block: null"); }

        if (!blockSelector)
        {
            //Debug.Log("Attempting block selector retrieval!");
            blockSelector = FindAnyObjectByType<BlockSelector>();
        }

        // Allow player to look around
        if (health > 0 && !gameIsWon)
        {
            Vector2 changeInMousePosition = lookInputAction.action.ReadValue<Vector2>();
            transform.Rotate(Vector3.up, changeInMousePosition.x * lookRotationSpeed * Time.deltaTime, Space.World);
            if (camera)
            {
                // look vertically
                lookPitch += -changeInMousePosition.y * lookRotationSpeed * Time.deltaTime;
                lookPitch = Mathf.Clamp(lookPitch, -90f, 90f);
                camera.transform.localRotation = Quaternion.Euler(lookPitch, camera.transform.localRotation.y, camera.transform.localRotation.z);
                //Debug.Log($"Local rotation: {camera.transform.localRotation}");
                //Debug.Log($"change in y: {changeInMousePosition.y}");
                //Debug.Log($"lookPitch: {lookPitch}");
            }
            else { Debug.Log("Player.gd: camera invalid!"); }
        }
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

        // Destroying blocks
        if (attackInputAction.action.ReadValue<float>() != 0) {
            if (blockSelector)
            {
                if (blockSelector.selectedBlock != null)
                {
                    BlockBehavior selectedBlockBehaviorComponent = blockSelector.selectedBlock.GetComponent<BlockBehavior>();
                    if (selectedBlockBehaviorComponent)
                    {
                        if (selectedBlockBehaviorComponent.toughness < strength)
                        {
                            selectedBlockBehaviorComponent.durability -= (strength - selectedBlockBehaviorComponent.toughness) * Time.deltaTime;
                            if (selectedBlockBehaviorComponent.durability < 0)
                            {
                                // Add to invenotry!
                                // FIrst, see if the block already exists in inventory.
                                // We can't use inventoryBlocks.IndexOf(blockSelector.selectedBlock) because even if the block
                                // is the same type (like dirt), the game will see them as separate GameObjects.
                                // So instead, we locate the blocks by their display name.
                                int currentItemNumber = 0;
                                int itemNumberOfBlockInInventory = -1;
                                while (currentItemNumber < inventoryBlocks.Count)
                                {
                                    if (inventoryBlocks[currentItemNumber].Count > 0)
                                    {
                                        BlockBehavior inventoryBlockBehaviorComponent = inventoryBlocks[currentItemNumber][0].GetComponent<BlockBehavior>();
                                        if (selectedBlockBehaviorComponent.displayName == inventoryBlockBehaviorComponent.displayName)
                                        {
                                            itemNumberOfBlockInInventory = currentItemNumber;
                                            break;
                                        }
                                    }
                                    currentItemNumber++;
                                }
                                if (itemNumberOfBlockInInventory == -1)
                                {
                                     Debug.Log("Item number -1!");
                                    // Then it doesn't exist in inventory yet
                                    // We can't directly add the selected block to the inventory since we
                                    // will be destroying the block, so when we try placing it, it will
                                    // be invalid.
                                    // Therefore, we create a copy of the block and store the copy into inventory,
                                    // so that way, we can later place it.
                                    // A more ideal inventory system would have a struct for each inventory
                                    // item (block type, durability, strength, etc), and then save and load the data of
                                    // that structure as needed. But since this is just a prototype, this will do.
                                    Debug.Log("making copy!");
                                    GameObject selectedBlockCopy = Instantiate(blockSelector.selectedBlock);
                                    selectedBlockCopy.SetActive(false);
                                    Debug.Log("Adding new list!");
                                    inventoryBlocks.Add(new List<GameObject> { selectedBlockCopy });
                                    inventoryQuantities.Add(1);
                                }
                                else
                                {
                                    Debug.Log("Item number not -1!");
                                    // It's already in the inventory
                                    inventoryQuantities[itemNumberOfBlockInInventory]++;

                                    // Add a new copy of the block that can be later placed
                                    Debug.Log("Creating new list!");
                                    GameObject selectedBlockCopy = Instantiate(blockSelector.selectedBlock);
                                    selectedBlockCopy.SetActive(false);
                                    Debug.Log("Adding block to list!");
                                    inventoryBlocks[itemNumberOfBlockInInventory].Add(selectedBlockCopy);
                                }
                                // Before destroying the block, remove references to it in the invenotry
                                // in case it was previously in the inventory (or else we will have lingering
                                // null entries in the inventory which we don't want)
                                for (int i = 0; i < inventoryBlocks.Count; i++) // go thorugh each inventory item
                                {
                                    for (int j = 0; j < inventoryBlocks[i].Count; j++) // go though each copy of the inventory item
                                    {
                                        if (blockSelector && blockSelector.selectedBlock)
                                        {
                                            if (blockSelector.selectedBlock == inventoryBlocks[i][j])
                                            {
                                                Debug.Log("Block found, removing!");
                                                inventoryBlocks[i].RemoveAt(j);
                                            }
                                        }
                                    }
                                }
                                Destroy(blockSelector.selectedBlock);
                                blockSelector.selectedBlockWasDestroyed = true;
                                Debug.Log($"Removed block!");
                            }
                        }
                    }
                    else { Debug.Log($"Player.cs: could not get Block Behavior! Selected block is {blockSelector.selectedBlock}"); }
                }
            }
        }
        if (durabilityText) 
        {
            if (blockSelector && blockSelector.selectedBlock != null) 
            {
                BlockBehavior selectedBlockBehaviorComponent = blockSelector.selectedBlock.GetComponent<BlockBehavior>();
                if (selectedBlockBehaviorComponent)
                {
                    durabilityText.text = $"Selected block durability: {selectedBlockBehaviorComponent.durability}";
                }
                else { Debug.Log($"Player.cs: could not get Block Behavior! Selected block is {blockSelector.selectedBlock}"); }
            }
            else { durabilityText.text = "Selected block durability: no block"; }
        }

        if (inventoryText)
        {
            inventoryText.text = "Inventory:\n";
            Debug.Log($"Inventory count is: {inventoryBlocks.Count}");
            int currentItemNumber = 0;
            while (currentItemNumber < inventoryBlocks.Count)
            {
                Debug.Log($"inventoryBlocks[currentItemNumber].Count is: {inventoryBlocks[currentItemNumber].Count}");
                if (inventoryBlocks[currentItemNumber].Count > 0)
                {
                    BlockBehavior blockBehaviorComponent = inventoryBlocks[currentItemNumber][0].GetComponent<BlockBehavior>();
                    if (blockBehaviorComponent) { inventoryText.text += $"{blockBehaviorComponent.displayName} x{inventoryQuantities[currentItemNumber]}\n"; }
                }
                currentItemNumber++;
            }
        }
        // Check if a multiple of four items exists in the inventory
        foreach (int quantity in inventoryQuantities)
        {
            if (quantity % 4 == 0) { multipleOfFourExistsInInventory = true; break; }
        }
        if (multipleOfFourExistsInInventory && health > 0 && !gameIsWon)
        {
            takeDamageTimer += Time.deltaTime;
            if (takeDamageTimer >= takeDamageTimerDuration)
            {
                health -= multipleOfFourItemsDamage;
                takeDamageTimer = 0;
            }

            // Prepare for next frame
            multipleOfFourExistsInInventory = false;
        }
        else
        {
            takeDamageTimer = 0;
        }

        if (healthText)
        {
            healthText.text = $"Health: {health}";
        }
        if (health <= 0)
        {
            if (feedbackText)
            {
                feedbackText.text = "You Died!";
            }
        }


        // Place blocks
        // Since player can only pick up dirt blocks in this prototype, just
        // use the first inventory slot as the selected slot
        if (placeAction.action.ReadValue<float>() != 0)
        {
            if (!blockIsAlreadyPlaced)
            {
                if (inventoryQuantities.Count > 0)
                {
                    if (inventoryQuantities[0] > 0)
                    {
                        if (blockSelector)
                        {
                            if (blockSelector.selectedBlock == null)
                            {
                                if (inventoryBlocks[0].Count > 0)
                                {
                                    // We can place the block
                                    inventoryBlocks[0][0].SetActive(true);
                                    inventoryBlocks[0][0].transform.position = blockSelector.transform.position;
                                    inventoryQuantities[0] -= 1;
                                    if (inventoryQuantities[0] <= 0)
                                    {
                                        inventoryQuantities.RemoveAt(0);
                                    }
                                    inventoryBlocks[0].RemoveAt(0);
                                    if (inventoryBlocks[0].Count <= 0) { inventoryBlocks.RemoveAt(0); }
                                    blockIsAlreadyPlaced = true;
                                }
                            }
                        }
                    }
                }
            }
        }
        else 
        {
            if (blockIsAlreadyPlaced) { blockIsAlreadyPlaced = false; }
        }
    }

    // FixedUpdate is called once every 50 seconds, regardless of frame rate
    void FixedUpdate() {

        // move player by velocity
        if (health > 0 && !gameIsWon)
        {
            float forwardAmount = moveForwardInputAction.action.ReadValue<float>() - moveBackwardInputAction.action.ReadValue<float>();
            float rightAmount = moveRightInputAction.action.ReadValue<float>() - moveLeftInputAction.action.ReadValue<float>();

            transform.position += transform.forward * forwardAmount * speed * Time.deltaTime;
            transform.position += transform.right * rightAmount * speed * Time.deltaTime;
        }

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
                BlockBehavior otherObjectAsBlock = otherObject.GetComponentInParent<BlockBehavior>();
                if (otherObjectAsBlock != null)
                {
                    if (!otherObjectAsBlock.objectExistsAbove)
                    {
                        transform.position = new Vector3(transform.position.x, otherObjectPosition.y + 0.75f, transform.position.z);
                        transform.position += transform.forward * 0.1f;
                    }
                }
                else { Debug.Log($"{this}: could not get block!"); }
            }
        }
        // Win condition
        else if (otherObject.CompareTag("Goal"))
        {
            Debug.Log("Goal touched!");
            if (!gameIsWon) { gameIsWon = true; }
            if (feedbackText) { feedbackText.text = "You win!"; }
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
