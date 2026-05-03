using UnityEngine;
using UnityEngine.UI;

namespace JM.NPC.Fish
{
    public class FishSpawn : MonoBehaviour
    {
        public Button buttonToClick;
        public FishBase fishToSpawn;
        public FishHandler handlerObject;
        public Sprite switchSprite;
        private bool spriteSwapped;

        void Start()
        {
            buttonToClick.onClick.AddListener(SpawnFish);
        }

        private void SpawnFish()
        {
            handlerObject.SpawnFish(fishToSpawn);
            Debug.Log(handlerObject.successfulSpawn);
            if (handlerObject.successfulSpawn == true)
            {
                SpriteSwap();
            }
        }

        private void SpriteSwap()
        {
            this.GetComponent<Image>().sprite = switchSprite;
        }
    }
}