using TMPro.Examples;
using UnityEngine;

namespace hb.Cicada
{
    public class WorldManager : MonoBehaviour
    {
        #region PROPERTIES

        [SerializeField] private GameObject[] weaponLoadout = new GameObject[3];
        [SerializeField] private GameObject[] gadgetLoadout = new GameObject[2];

        [SerializeField] private GameObject emptyItemSlot;

        public static WorldManager Instance;

        #endregion


        #region UNITY

        private void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        #endregion


        #region METHODS

        public void SetPrimaryWeapon(GameObject weapon)
        {
            weaponLoadout[0] = weapon;
        }

        public void SetSecondaryWeapon(GameObject weapon)
        {
            weaponLoadout[1] = weapon;
        }

        public void SetMeleeWeapon(GameObject weapon)
        {
            weaponLoadout[2] = weapon;
        }

        public void SetGadget1(GameObject gadget)
        {
            gadgetLoadout[0] = gadget;
        }
        public void SetGadget2(GameObject gadget)
        {
            gadgetLoadout[1] = gadget;
        }

        public void SetPlayerInventory(Inventory player)
        {
            //Inventory player = FindAnyObjectByType<Inventory>();

            if (weaponLoadout != null)
            {
                player.startItems.Clear();

                for (int i = 0; i < weaponLoadout.Length; i++)
                {
                    if (weaponLoadout[i].GetComponent<InventoryItem>() != null)
                    {   
                        player.startItems.Add(weaponLoadout[i].GetComponent<InventoryItem>());
                    }

                }
            }

            if (gadgetLoadout != null)
            {
                for (int i = 0; i < gadgetLoadout.Length; i++)
                {

                    if (gadgetLoadout[i].GetComponent<Gadget>().gadgetProfileData != null)
                    {

                        player.gadgets.Add(gadgetLoadout[i].GetComponent<Gadget>().gadgetProfileData);

                    }
                    else
                    {
                        Debug.Log("This means the world manager gadgtets cannot find a component FadgetProf");
                    }

                }
            }

        }

        #endregion
    }
}
