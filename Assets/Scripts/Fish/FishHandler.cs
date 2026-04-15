using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static JM.NPC.Fish.FishHandler;

namespace JM.NPC.Fish
{
    public class FishHandler : MonoBehaviour
    {
        public Transform fishHolder;
        public List<GameObject> fishArray;
        public List<FishBase> fishArraySave;
        bool fishHidden = false;
        public Material origMaterial;
        public Material shadowMaterial;
        public CurrencyHandler currencyHandler;
        public string message;
        [SerializeField] public static TooltipManager _instance;
        private bool TooltipActive = false;
        private int layerOrder = 4;

        public void SpawnFish(FishBase _fishToSpawn) // contains all game info for spawning fish
        {
            if (fishHidden == false && _fishToSpawn.price <= currencyHandler.shellsCurrency)
            {
                Debug.Log("FishSpawn " + _fishToSpawn);
                currencyHandler.shellsCurrency -= _fishToSpawn.price;
                SpawnFishProcess(_fishToSpawn);
                _fishToSpawn.fishName = _fishToSpawn.names[Random.Range(0, _fishToSpawn.names.Length)];
            } else {
                if (_fishToSpawn.price >= currencyHandler.shellsCurrency)
                {
                    message = "Not enough Shells!";
                }
                if (fishHidden == true)
                {
                    message = "Fish cannot be spawned in Hidden Mode.";
                }
                TooltipManager._instance.SetAndShowToolTip(message);
            }
        }

        public void SpawnFishProcess(FishBase fish) // contains all code for actually spawning fish
        {
            GameObject fishToSpawn = Instantiate(fish.fishPrefab, transform.position, Quaternion.identity, fishHolder);
            Animator spriteCapsule1 = fishToSpawn.GetComponent<Animator>();
            spriteCapsule1.runtimeAnimatorController = fish.animation;
            SetFishInfo(fish, fishToSpawn);
            fishArray.Add(fishToSpawn);
            fishArraySave.Add(fish);
        }

        public void SetFishInfo(FishBase fishType, GameObject fishObject)
        {
            fishObject.GetComponent<FishBehaviour>().fishName = fishType.fishName;
            fishObject.GetComponent<FishBehaviour>().fishSpeed = fishType.speed;
            fishObject.GetComponent<FishBehaviour>().fishType = fishType.type;
            fishObject.GetComponent<FishBehaviour>().timer = fishType.moneyRate;
            fishObject.GetComponent<DraggableItem>().colliderBounds = GameObject.FindWithTag("DragBounds").GetComponent<BoxCollider2D>();
            fishObject.GetComponent<DraggableItem>().hasBounds = true;
            fishObject.GetComponent<SpriteRenderer>().sortingOrder = layerOrder;
            layerOrder++;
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
                        fishArray[i].GetComponent<BoxCollider2D>().enabled = false;//fish is unclickable and hidden behind in the background 
                        fishArray[i].GetComponent<SpriteRenderer>().sortingOrder = (i+4);
                        fishArray[i].GetComponent<SpriteRenderer>().material = shadowMaterial;
                        fishHidden = true;
                    }
                    else
                    {
                        fishArray[i].GetComponent<BoxCollider2D>().enabled = true;// fish can be clicked and put in front as usual in the game
                        fishArray[i].GetComponent<SpriteRenderer>().sortingOrder = (i + 4);
                        fishArray[i].GetComponent<SpriteRenderer>().material = origMaterial;
                        fishHidden = false;
                    }
                }
            }
        }

        public void DestroyChildren()
        {
            while (transform.childCount > 0)
            {
                DestroyImmediate(transform.GetChild(0).gameObject);
            }
        }

        public class FishContainer
        {
            public SerializableFish[] fishes;
            public FishHandler reference;
            public FishContainer(List<FishBase> fishArray)
            {
                if (fishArray != null)
                {
                    fishes = new SerializableFish[fishArray.Count];
                    for (int i = 0; i < fishArray.Count; i++)
                    {
                        if (fishArray[i] != null)
                            fishes[i] = new SerializableFish(fishArray[i]);
                    }
                }
            }

            public void CreateFish()
            {
                for (int i = 0; i < fishes.Length; i++)
                {
                    if (fishes[i] != null)
                        reference.SpawnFishProcess(fishes[i].fishType);
                }
            }
        }

        public void SaveFish(string saveFilePath)
        {
            FishContainer fishContainer = new FishContainer(fishArraySave);
            for (int i = 0; i < fishArray.Count; i++)
            {
                fishContainer.fishes[i].fishType = fishArraySave[i];
            }
            string json = JsonUtility.ToJson(fishContainer, true);
            System.IO.File.WriteAllText(saveFilePath, json);
            Debug.Log($"Fishies to {saveFilePath}");
        }

        public void LoadFish(string loadFilePath) 
        {
            DestroyChildren();
            string json = System.IO.File.ReadAllText(loadFilePath);
            FishContainer fishReferences = JsonUtility.FromJson<FishContainer>(json);
            Debug.Log(fishReferences.fishes[0].fishName);
            fishReferences.reference = this;
            fishReferences.CreateFish();
            Debug.Log($"Fishies to {loadFilePath}");
        }
    }
}