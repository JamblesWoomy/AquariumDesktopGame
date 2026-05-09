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
        public bool successfulSpawn;
        [SerializeField] public static TooltipManager _instance;
        private bool TooltipActive = false;
        private int layerOrder = 44;
        public int fishCount = 0;

        public void SpawnFish(FishBase _fishToSpawn) // contains all game info for spawning fish
        {
            successfulSpawn = false;
            if (fishHidden == false && _fishToSpawn.price <= currencyHandler.shellsCurrency)
            {
                Debug.Log("FishSpawn " + _fishToSpawn);
                currencyHandler.shellsCurrency -= _fishToSpawn.price;
                _fishToSpawn.fishName = _fishToSpawn.names[Random.Range(0, _fishToSpawn.names.Length)];
                SpawnFishProcess(_fishToSpawn);
                message = _fishToSpawn.fishName + " has been added to the aquarium!";
                TooltipManager._instance.SetAndShowToolTip(message);
                successfulSpawn = true;
            } else {
                if (_fishToSpawn.price >= currencyHandler.shellsCurrency)
                {
                    Debug.Log("1");
                    message = "Not enough Shells!";
                    TooltipManager._instance.SetAndShowToolTip(message);
                    _fishToSpawn = null;
                }
                if (fishHidden == true)
                {
                    Debug.Log("2");
                    message = "Fish cannot be spawned in Hidden Mode.";
                    TooltipManager._instance.SetAndShowToolTip(message);
                    _fishToSpawn = null;
                }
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
            fishCount++;
        }
       
        public void SetFishInfo(FishBase fishType, GameObject fishObject)
        {
            fishObject.name = fishType.fishName;
            fishObject.GetComponent<FishBehaviour>().name = fishType.fishName;
            fishObject.GetComponent<FishBehaviour>().fishSpeed = fishType.speed;
            fishObject.GetComponent<FishBehaviour>().fishType = fishType.type;
            fishObject.GetComponent<FishBehaviour>().timer = fishType.moneyRate;
            fishObject.GetComponent<FishBehaviour>().id = fishCount;
            fishObject.GetComponent<DraggableItem>().colliderBounds = GameObject.FindWithTag("DragBounds").GetComponent<BoxCollider2D>();
            fishObject.GetComponent<DraggableItem>().hasBounds = true;
            fishObject.GetComponent<SpriteRenderer>().sortingOrder = layerOrder;
            layerOrder--;
            if (layerOrder < 4)
            {
                layerOrder = 44;
            }
        }

        public void SellFish(int fishID)
        {
            if (fishID > fishArraySave.Count - 1)
            {
                Debug.Log(fishID);
                fishID--;
            }
            fishCount--;
            Debug.Log("Sellem");
            currencyHandler.shellsCurrency += (fishArraySave[fishID].price);
            Destroy(fishArray[fishID]);
            fishArray.RemoveAt(fishID);
            fishArraySave.RemoveAt(fishID);
            ResetFishID();
        }

        public void ResetFishID()
        {
            for (int i = 0; i < fishArray.Count; i++)
            {
                fishArray[i].GetComponent<FishBehaviour>().id = i;
            }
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

        public class FishContainer
        {
            public SerializableFish[] fishes;
            public FishHandler reference;
            public FishContainer(List<FishBase> fishArraySave)
            {
                if (fishArraySave != null)
                {
                    fishes = new SerializableFish[fishArraySave.Count];
                    for (int i = 0; i < fishArraySave.Count; i++)
                    {
                        if (fishArraySave[i] != null)
                            fishes[i] = new SerializableFish(fishArraySave[i]);
                    }
                }
            }

            public void CreateFish()
            {
                for (int i = 0; i < fishes.Length; i++)
                {
                    if (fishes[i].fishType == null)
                    {
                        Debug.Log("FUJDIUOHFRIYHGBWEIULHFIUHJFIWYHEBFIWUN");
                    } else
                    {
                        if (fishes[i] != null)
                            reference.SpawnFishProcess(fishes[i].fishType);
                    }                        
                }
            }
        }

        public void SaveFish(string saveFilePath)
        {
            FishContainer fishContainer = new FishContainer(fishArraySave);
            for (int i = 0; i < fishArray.Count; i++)
            {
                Debug.Log(fishArraySave[i].fishName);
                fishContainer.fishes[i].fishType = fishArraySave[i];
                fishContainer.fishes[i].fishName = fishArraySave[i].fishName;
            }
            fishContainer.reference = this;
            string json = JsonUtility.ToJson(fishContainer, true);
            System.IO.File.WriteAllText(saveFilePath, json);
            Debug.Log($"Fishies to {saveFilePath}");
        }

        public void LoadFish(string loadFilePath) 
        {
            while (transform.childCount > 0)
            {
                DestroyImmediate(transform.GetChild(0).gameObject);
            }
            fishArray.Clear();
            fishArraySave.Clear();
            string json = System.IO.File.ReadAllText(loadFilePath);
            FishContainer fishReferences = JsonUtility.FromJson<FishContainer>(json);
            fishCount = 0;
            for (int i = 0; i < fishReferences.fishes.Length; i++)
            {
                Debug.Log(fishReferences.fishes[i].fishName);
            }
            fishReferences.reference = this;
            fishReferences.CreateFish();
            Debug.Log($"Fishies to {loadFilePath}");
        }
    }
}