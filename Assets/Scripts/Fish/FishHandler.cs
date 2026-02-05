using UnityEngine;
using System.Collections.Generic;

namespace JM.NPC.Fish
{
    public class FishHandler : MonoBehaviour
    {
        public Transform fishHolder;
        public List<GameObject> fishArray;
        bool fishHidden = false;

        public void SpawnFish(FishBase _fishToSpawn)
        {
            if (fishHidden == false)
            {
                Debug.Log("FishSpawn " + _fishToSpawn);
                GameObject fishToSpawn = Instantiate(_fishToSpawn.fishPrefab, transform.position, Quaternion.identity, fishHolder);
                Animator spriteCapsule1 = fishToSpawn.GetComponent<Animator>();
                spriteCapsule1.runtimeAnimatorController = _fishToSpawn.animation;
                SetFishInfo(_fishToSpawn, fishToSpawn);
                fishArray.Add(fishToSpawn);
            }
        }

        public void SetFishInfo(FishBase fishType, GameObject fishObject)
        {
            fishObject.GetComponent<FishBehaviour>().fishName = fishType.names[Random.Range(0, fishType.names.Length)];
            fishObject.GetComponent<FishBehaviour>().fishSpeed = fishType.speed;
            fishObject.GetComponent<FishBehaviour>().fishType = fishType.type;
            fishObject.GetComponent<FishBehaviour>().timer = fishType.moneyRate;
            fishObject.GetComponent<DraggableItem>().colliderBounds = GameObject.FindWithTag("DragBounds").GetComponent<BoxCollider2D>();
            fishObject.GetComponent<DraggableItem>().hasBounds = true;
        }

        public void ToggleFishColliders()
        {
            if (fishArray.Count == 0)
            {
                Debug.Log("No fish in aquarium.");
            } else
            {
                for (int i = 0; i < fishArray.Count; i++)
                {
                    if (fishArray[i].GetComponent<BoxCollider2D>().enabled != false)
                    {
                        fishArray[i].GetComponent<BoxCollider2D>().enabled = false;
                        fishArray[i].GetComponent<SpriteRenderer>().sortingOrder = 0;
                        fishHidden = true;
                    }
                    else
                    {
                        fishArray[i].GetComponent<BoxCollider2D>().enabled = true;
                        fishArray[i].GetComponent<SpriteRenderer>().sortingOrder = 4;
                        fishHidden = false;
                    }
                }
            }
        }
    }
}