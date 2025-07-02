using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace hb.Cicada
{
    [CreateAssetMenu(menuName = "Hayden/FPS Framework/Inventory Collectable Identifier", fileName = "New Inventory Collectable Identifier")]
    public class InventoryCollectableIdentifier : ScriptableObject
    {
        public string displayName = "Default Collectable";
    }
}