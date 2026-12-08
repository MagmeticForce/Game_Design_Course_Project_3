using UnityEngine;

public class BlockBehavior : MonoBehaviour
{
    public bool objectExistsAbove;
    private Collider collidingObjectAbove;

    private Collider[] hitBuffer = new Collider[32]; // pre-allocate array of colliders

    [SerializeField] private GameObject visualAndHitboxes;

    [SerializeField] public float toughness;

    [SerializeField] public string displayName;

    public float durability;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectExistsAbove = false;
        durability = toughness;
    }

    // Update is called once per frame
    void Update()
    {
        // For testing (don't run the game for too long if you uncomment this!):
        //Debug.Log($"{this}: objectExistsAbove is {objectExistsAbove}!");
    }

    void FixedUpdate()
    {
        // Go through everything currently touching the block
        Vector3 collisionZone = new Vector3(1.1f, 1.1f, 1.1f);
        int numberOfCollisions = Physics.OverlapBoxNonAlloc(
            /* box center point: */ transform.position, 
            /* half of box total size: */ collisionZone / 2.0f, 
            /* where to store each collider: */ hitBuffer, 
            /* orientation: */ transform.rotation
        );

        for /* the following block of code */
        (
            /* do this before going through it: */ int currentCollider = 0;
            /* keep going through it over and over as long as: */ currentCollider < numberOfCollisions;
            /* after going through it each time, do this: */ currentCollider++
        )
        {
            Collider touchingCollider = hitBuffer[currentCollider];

            // gameObject is the GameObject instance this script is attached to.
            if (touchingCollider.gameObject == gameObject) { continue; }

            if (touchingCollider.transform.position.y > transform.position.y && touchingCollider.transform.position.x == transform.position.x && touchingCollider.transform.position.z == transform.position.z)
            {
                objectExistsAbove = true;
                collidingObjectAbove = touchingCollider;
                break;
            }
            else { objectExistsAbove = false; }

        }

    }

    private void OnTriggerEnter(Collider otherObject)
    {
        //if (otherObject.transform.position.y > transform.position.y && otherObject.transform.position.x == transform.position.x && otherObject.transform.position.z == transform.position.z)
        //{
        //    objectExistsAbove = true;
        //    collidingObjectAbove = otherObject;
        //}
    }

    private void OnTriggerExit(Collider otherObject)
    {
        //if (otherObject == collidingObjectAbove)
        //{ objectExistsAbove = false; }

    }
}