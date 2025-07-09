using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace hb.Cicada
{
    public class RadialInventory : MonoBehaviour
    {
        public static RadialInventory Instance;

        [SerializeField] private GameObject radialInventoryGameObject;

        //public GadgetProfileData activeGadget { get; set; }

        [SerializeField] private Image activeGadgetIcon;
        [SerializeField] private TextMeshProUGUI activeGadgetAmountText;

        private void Awake()
        {
            Instance = this;
        }

        public GameObject GetRadialInventoryGameObject()
        {
            return radialInventoryGameObject;
        }

        public void SetActiveGadget(GadgetProfileData gadget)
        {
            activeGadgetAmountText.text = gadget.amount.ToString();
            activeGadgetIcon.sprite = gadget.gadgetIcon;

        }
    }

}