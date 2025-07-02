using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace hb.Cicada
{
    [AddComponentMenu("HB/Managers/Game Manager")]
    public class GameManager : MonoBehaviour
    {
        public static GameManager instance;

        [SerializeField] DeathCamera deathCamera;
        [SerializeField] UIManager uIManager;

        private void Awake()
        {
            if(instance == null)
            {
                instance = this;
            }
            else
                Destroy(gameObject);

            Instantiate(deathCamera, transform);
            Instantiate(uIManager, transform);
        }
    }
}