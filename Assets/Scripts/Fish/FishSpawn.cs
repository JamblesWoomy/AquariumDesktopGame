using UnityEngine;
using UnityEngine.UI;

namespace JM.NPC.Fish
{
    public class FishSpawn : MonoBehaviour
    {
        public Button buttonToClick;
        public FishBase fishToSpawn;
        public FishHandler handlerObject;

        void Start()
        {
            buttonToClick.onClick.AddListener(SpawnFish);
        }

        private void SpawnFish()
        {
            Debug.Log("FishSpawn " + fishToSpawn);
            Debug.Log("FishSpawn " + handlerObject);
            handlerObject.SpawnFish(fishToSpawn);
        }
    }
}