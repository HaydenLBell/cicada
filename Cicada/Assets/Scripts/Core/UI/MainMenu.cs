using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace hb.Cicada
{
   

    public class MainMenu : MonoBehaviour
    {
        [Header("Menus")]
        [SerializeField] GameObject operationalMenu;
        [SerializeField] GameObject graphicalMenu;

        [Header("States")]
        private bool startProcess;

        public void Awake()
        {
            graphicalMenu.SetActive(true);
            operationalMenu.SetActive(false);
        }

        public void Update()
        {
            if (!startProcess)
                InputSystem.onAnyButtonPress.CallOnce(ctrl => StartProcess());

        }
        public void LoadGame(string name)
        {
            LoadingScreen.LoadScene(name);
        }

        public void Quit()
        {
            Application.Quit();
        }

        private void StartProcess()
        {
            if(graphicalMenu && operationalMenu)
            {
                graphicalMenu.SetActive(false);
                operationalMenu.SetActive(true);
            }
        }
    }
}