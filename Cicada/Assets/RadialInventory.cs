using UnityEngine;

namespace hb.Cicada
{
    public class RadialInventory : MonoBehaviour
    {
        [SerializeField] private GameObject radialInventoryGameObject;

        public GadgetProfileData activeGadget;


        public GameObject GetRadialInventoryGameObject()
        {
            return radialInventoryGameObject;
        }
    }

}