using UnityEngine;

namespace JM.NPC.Decoration
{
    [CreateAssetMenu(fileName = "New Decoration", menuName = "Create New Decoration")]
    public class DecorationBase : ScriptableObject
    {
        public enum decorationType
        {
            Middle,
            Large,
            Sticker
        }

        public enum decorationName
        {
            [Header("Medium Decoration")]
            Chest,
            Conch,
            Umbrella

            //[Header("Large Decoration")]

            //[Header("Sticker Decoration")]
        };

        // Object Properties
        public decorationType type; // The type of decoration, determines what size it will be
        public decorationName name; // Name of the decoration
        public GameObject decorationPrefab; // the object that represents the fish in game
        public Sprite sprite; // holds the sprite of the fish
        public float price; // the currency needed to spawn the decoration
    }
}