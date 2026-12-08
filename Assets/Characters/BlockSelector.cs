using UnityEngine;

public class BlockSelector : MonoBehaviour
{

    public GameObject selectedBlock = null;
    private GameObject blockWaitingToBecomeSelectedBlock = null;
    public bool selectedBlockWasDestroyed = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (selectedBlockWasDestroyed)
        {
            selectedBlock = null;
            if (blockWaitingToBecomeSelectedBlock != null)
            {
                selectedBlock = blockWaitingToBecomeSelectedBlock;
                blockWaitingToBecomeSelectedBlock = null;
            }
            selectedBlockWasDestroyed = false;
        }
    }

    private void OnTriggerEnter(Collider enteredColliderComponent)
    {
        // Debug.Log($"{enteredColliderComponent} entered!");
        if (enteredColliderComponent.CompareTag("Block"))
        {
            GameObject enteredGameObject = enteredColliderComponent.gameObject.transform.parent.gameObject;
            if (enteredGameObject)
            {
                if (selectedBlock != null)
                {
                    blockWaitingToBecomeSelectedBlock = enteredGameObject; // becomes selected block in OnTriggerExit...the current selected block must first give up its selected state before we proceed to give the waiting block the selected state.
                }
                else { selectedBlock = enteredGameObject; }
            }
            else { Debug.Log($"{this}: could not get block!"); }
        }
    }

    private void OnTriggerExit(Collider exitedColliderComponent)
    {
        if (exitedColliderComponent.CompareTag("Block"))
        {
            GameObject exitedGameObject = exitedColliderComponent.gameObject.transform.parent.gameObject;
            if (exitedGameObject != null)
            {
                if (selectedBlock == exitedGameObject)
                {
                    selectedBlock = null;
                    if (blockWaitingToBecomeSelectedBlock != null)
                    {
                        selectedBlock = blockWaitingToBecomeSelectedBlock;
                        blockWaitingToBecomeSelectedBlock = null;
                    }
                }
            }
        }
    }
}
