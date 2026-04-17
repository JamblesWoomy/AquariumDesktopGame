using UnityEngine;

namespace JM.NPC.Decoration
{
    [System.Serializable]
    public class SerializableDecoration
    {
        public DecorationBase decorationType;
        public Vector2 coordinates;

        public SerializableDecoration(DecorationBase decoration)
        {
            
        }
    }
}
