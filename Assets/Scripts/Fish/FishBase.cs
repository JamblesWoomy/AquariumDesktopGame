using UnityEngine;

namespace JM.NPC.Fish
{
    [CreateAssetMenu(fileName = "New Fish", menuName = "Create New Fish")]
    public class FishBase : ScriptableObject
    {
        public enum fishType
        {
            //SWIMMING FISH
            Goldfish,
            BTFlyfish,
            BlueTang,
            Bitterling,
            Betta,
            Discus,
            FAFish,
            Gramma,
            Puffer
        };

        // Display Stats
        /*name
         *species
         *family
         *habitat
         */

        // Object Properties
        public fishType type; // The type of fish, determines what object it will be
        public string[] names; // The names that may be selected at random
        public string fishName;
        public GameObject fishPrefab; // the object that represents the fish in game
        public RuntimeAnimatorController animation; // holds the sprite of the fish
        public float speed; // movement speed of the fish
        public float moneyRate; // rate at which the fish will produce currency
        public float price; // the currency needed to spawn the fish
    }
}