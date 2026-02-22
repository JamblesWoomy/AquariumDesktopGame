using UnityEngine;
using System.Collections.Generic;

namespace JM.NPC.Decoration
{
    public class DecorationHandler : MonoBehaviour
    {
        public Transform decoHolder;
        public Vector3 decoBounds;
        public GameObject decoParent;
        public List<GameObject> decoArray;
        public CurrencyHandler currencyHandler;
        public string message;
        public static TooltipManager _instance;

        public void SpawnDeco(DecorationBase _decoToSpawn)
        {
            if (_decoToSpawn.price <= currencyHandler.shellsCurrency)
            {
                currencyHandler.shellsCurrency -= _decoToSpawn.price;
                GameObject decoToSpawn = Instantiate(_decoToSpawn.decorationPrefab, transform.position, Quaternion.identity, decoHolder);
                decoToSpawn.GetComponent<SpriteRenderer>().sprite = _decoToSpawn.sprite;
                decoBounds = decoToSpawn.GetComponent<BoxCollider2D>().size;
                decoToSpawn.GetComponent<DraggableItem>().colliderBounds = GameObject.FindWithTag("DragBounds").GetComponent<BoxCollider2D>();
                decoToSpawn.GetComponent<DraggableItem>().hasBounds = true;
                decoToSpawn.GetComponent<DraggableItem>().originalParent = decoParent;
                decoToSpawn.GetComponent<DraggableItem>().dragParent = null;
                decoBounds.x = decoToSpawn.GetComponent<SpriteRenderer>().bounds.size.x / 2;
                decoBounds.y = decoToSpawn.GetComponent<SpriteRenderer>().bounds.size.y / 2 + 0.03f;
                decoToSpawn.GetComponent<BoxCollider2D>().size = decoBounds;
                decoArray.Add(decoToSpawn);
            } else
            {
                message = "Not enough Shells!";
                TooltipManager._instance.SetAndShowToolTip(message);
            }
        }
    }
}