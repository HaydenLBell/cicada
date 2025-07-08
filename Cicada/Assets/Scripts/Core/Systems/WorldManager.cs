using UnityEngine;

namespace hb.Cicada
{
    public class WorldManager : MonoBehaviour
    {
        #region PROPERTIES

        [SerializeField] private GameObject[] weaponLoadout = new GameObject[3];
        [SerializeField] private GameObject[] toolsLoadout = new GameObject[2];

        [SerializeField] private GameObject emptyWeapon;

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

            /*if (toolsLoadout != null)
            {
                for (int i = 0; i < toolsLoadout.Length; i++)
                {
                    if (toolsLoadout[i].GetComponent<Tool>() != null)
                    {
                        player.tools.Add(toolsLoadout[i].GetComponent<Tool>());
                    }

                }
            }*/

        }

        #endregion
    }
}
