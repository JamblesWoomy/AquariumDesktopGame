using UnityEngine;
using System.Collections.Generic;
using static JM.NPC.Decoration.DecorationHandler;

namespace JM.NPC.Decoration
{
    public class DecorationHandler : MonoBehaviour
    {
        public Transform decoHolder;
        public Vector3 decoBounds;
        public GameObject decoParent;
        public List<GameObject> decoArray;
        public List<DecorationBase> decoArraySave;
        public CurrencyHandler currencyHandler;
        public string message;
        public static TooltipManager _instance;

        public void SpawnDeco(DecorationBase _decoToSpawn)
        {
            if (_decoToSpawn.price <= currencyHandler.shellsCurrency)
            {
                currencyHandler.shellsCurrency -= _decoToSpawn.price;
                SpawnDecoProcesses(_decoToSpawn);
            }
            else
            {
                message = "Not enough Shells!";
                TooltipManager._instance.SetAndShowToolTip(message);
            }
        }

        public void SpawnDecoProcesses(DecorationBase deco)
        {
            GameObject decoToSpawn = Instantiate(deco.decorationPrefab, transform.position, Quaternion.identity, decoHolder);
            decoToSpawn.GetComponent<SpriteRenderer>().sprite = deco.sprite;
            decoBounds = decoToSpawn.GetComponent<BoxCollider2D>().size;
            decoToSpawn.GetComponent<DraggableItem>().colliderBounds = GameObject.FindWithTag("DragBounds").GetComponent<BoxCollider2D>();
            decoToSpawn.GetComponent<DraggableItem>().hasBounds = true;
            decoToSpawn.GetComponent<DraggableItem>().originalParent = decoParent;
            decoToSpawn.GetComponent<DraggableItem>().dragParent = null;
            decoBounds.x = decoToSpawn.GetComponent<SpriteRenderer>().bounds.size.x / 2;
            decoBounds.y = decoToSpawn.GetComponent<SpriteRenderer>().bounds.size.y / 2 + 0.03f;
            decoToSpawn.GetComponent<BoxCollider2D>().size = decoBounds;
            decoArray.Add(decoToSpawn);
            decoArraySave.Add(deco);
        }

        public class DecoContainer
        {
            public SerializableDecoration[] decorations;
            public DecorationHandler reference;
            public float referenceCurrency;
            public DecoContainer(List<DecorationBase> decoArray)
            {
                if (decoArray != null)
                {
                    decorations = new SerializableDecoration[decoArray.Count];
                    for (int i = 0; i < decoArray.Count; i++)
                    {
                        if (decoArray[i] != null)
                            decorations[i] = new SerializableDecoration(decoArray[i]);
                    }
                }
            }

            public void CreateDeco()
            {
                for (int i = 0; i < decorations.Length; i++)
                {
                    if (decorations[i] != null)
                    {
                        reference.SpawnDecoProcesses(decorations[i].decorationType);
                    }                        
                }
            }
        }

        public void SaveDeco(string saveFilePath)
        {
            DecoContainer decoContainer = new DecoContainer(decoArraySave);
            for (int i = 0; i < decoArray.Count; i++)
            {
                decoContainer.decorations[i].decorationType = decoArraySave[i];
                decoContainer.decorations[i].coordinates = decoArray[i].transform.localPosition;
            }
            decoContainer.referenceCurrency = currencyHandler.shellsCurrency;
            string json = JsonUtility.ToJson(decoContainer, true);
            System.IO.File.WriteAllText(saveFilePath, json);
            Debug.Log($"Decos to {saveFilePath}");
        }

        public void LoadDeco(string loadFilePath)
        {
            while (transform.childCount > 0)
            {
                DestroyImmediate(transform.GetChild(0).gameObject);
            }
            decoArray.Clear();
            decoArraySave.Clear();
            string json = System.IO.File.ReadAllText(loadFilePath);
            DecoContainer decoReferences = JsonUtility.FromJson<DecoContainer>(json);
            decoReferences.reference = this;
            decoReferences.CreateDeco();
            for (int i = 0; i < decoArray.Count; i++)
            {
                decoArray[i].transform.localPosition = decoReferences.decorations[i].coordinates;
            }
            currencyHandler.shellsCurrency = decoReferences.referenceCurrency;
            Debug.Log($"Decos to {loadFilePath}");
        }
    }
}