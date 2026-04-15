using UnityEngine;

namespace JM.NPC.Fish
{
    [System.Serializable]
    public class SerializableFish
    {
        public string fishName;
        public FishBase fishType;

        public SerializableFish(FishBase fish)
        {
            fishName = fish.fishName;
        }
    }
}