using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

namespace JM.NPC.Fish
{
    public class FishBehaviour : MonoBehaviour
    {
        [SerializeField] float range;
        [SerializeField] float maxDistance;
        [SerializeField] CapsuleCollider2D movementBounds;
        [SerializeField] GameObject pointSource;

        //Fish Stats
        public int id;
        public float fishSpeed;
        public float timer;
        public string name;
        public Tooltip toolRef;
        public FishBase.fishType fishType; // The type of fish, determines what object it will be


        private Vector3 velocity = Vector3.zero;
        private Transform fishParent;
        private GameObject colliderSource;
        private CurrencyHandler currencyAdd;
        private FishHandler parentObject;
        private Vector2 wayPoint;
        private SpriteRenderer spriteCapsule;
        private bool spriteFlipped;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            fishParent = GameObject.FindWithTag("FishParent").transform;
            pointSource = Instantiate(pointSource, this.transform.position, Quaternion.identity, fishParent);
            colliderSource = GameObject.FindWithTag("Collider");
            currencyAdd = GameObject.FindWithTag("CurrencyHolder").GetComponent<CurrencyHandler>();
            parentObject = GameObject.FindWithTag("FishParent").GetComponent<FishHandler>();
            movementBounds = colliderSource.GetComponent<CapsuleCollider2D>();
            spriteCapsule = this.GetComponent<SpriteRenderer>();
            this.toolRef.message = name;
            StartCoroutine(fishMovement());
        }

        public void OnMouseDown()
        {
            if (Input.GetKey("left shift"))
            {
                Destroy(pointSource);
                parentObject.SellFish(id);
            }
        }

        private IEnumerator fishMovement()
        {
            while (true)
            {
                timer -= Time.deltaTime;
                transform.position = Vector3.SmoothDamp(transform.position, pointSource.transform.position, ref velocity, fishSpeed);// Move to target
                if (Vector2.Distance(transform.position, pointSource.transform.position) < range) // Change target on reaching target
                {
                    SetNewDestination();
                }
                if (pointSource.transform.position.x < movementBounds.bounds.min.x
                    || pointSource.transform.position.x > movementBounds.bounds.max.x
                    || pointSource.transform.position.y < movementBounds.bounds.min.y
                    || pointSource.transform.position.y > movementBounds.bounds.max.y)// Failsafe to prevent fish from moving outside of the fishbowl
                {
                    SetNewDestination();
                }
                if (timer < 0)
                {
                    giveCurrency();
                    timer = 6;
                }
                yield return null;
            }
        }

        void SetNewDestination()
        {
            pointSource.transform.position = new Vector2(Random.Range(movementBounds.bounds.min.x, movementBounds.bounds.max.x), Random.Range(movementBounds.bounds.min.y, movementBounds.bounds.max.y));
            if (this.transform.position.x > pointSource.transform.position.x && spriteFlipped == false)
            {
                spriteCapsule.flipX = true;
            }
            else
            {
                spriteCapsule.flipX = false;
            }
        }

        void giveCurrency()
        {
            currencyAdd.shellsCurrency += 1;
        }
    }
}