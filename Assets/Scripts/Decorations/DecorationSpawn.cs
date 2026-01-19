using UnityEngine;
using UnityEngine.UI;

namespace JM.NPC.Decoration
{
    public class DecorationSpawn : MonoBehaviour
    {
        public Button buttonToClick;
        public DecorationBase decoToSpawn;
        public DecorationHandler handlerObject;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            buttonToClick.onClick.AddListener(SpawnDeco);
        }

        private void SpawnDeco()
        {
            Debug.Log("DecorationSpawn " + decoToSpawn);
            Debug.Log("DecorationSpawn " + handlerObject);
            handlerObject.SpawnDeco(decoToSpawn);
        }
    }
}