using UnityEngine;

namespace JM.NPC.Fish
{
    public class FishHandler : MonoBehaviour
    {
        public Transform fishHolder;

        public void SpawnFish(FishBase _fishToSpawn)
        {
            Debug.Log("FishSpawn " + _fishToSpawn);
            GameObject fishToSpawn = Instantiate(_fishToSpawn.fishPrefab, transform.position, Quaternion.identity, fishHolder);
            Animator spriteCapsule1 = fishToSpawn.GetComponent<Animator>();
            spriteCapsule1.runtimeAnimatorController = _fishToSpawn.animation;
            SetFishInfo(_fishToSpawn, fishToSpawn);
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
    }
}