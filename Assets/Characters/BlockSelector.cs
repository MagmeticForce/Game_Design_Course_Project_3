using UnityEngine;

public class BlockSelector : MonoBehaviour
{

    public Block selectedBlock;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider otherObject)
    {
        if (otherObject.CompareTag("Block"))
        {
            Block otherObjectAsBlock = otherObject.GetComponentInParent<Block>();
            if (otherObjectAsBlock != null)
            {
                selectedBlock = otherObjectAsBlock;
            }
            else { Debug.Log($"{this}: could not get block!"); }
        }
    }
}
