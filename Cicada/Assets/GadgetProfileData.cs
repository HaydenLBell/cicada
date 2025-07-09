using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace hb.Cicada
{
    [CreateAssetMenu(fileName = "New Gadget Data", menuName = "HB/Items/Gadget Profile")]
    public class GadgetProfileData : InventoryCollectableIdentifier
    {
        public int amount;
        public Sprite gadgetIcon;
    }
}