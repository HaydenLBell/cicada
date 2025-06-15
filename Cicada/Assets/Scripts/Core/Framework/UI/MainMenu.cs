using UnityEngine;

namespace Akila.FPSFramework
{

    public class MainMenu : MonoBehaviour
    {
        public void LoadGame(string name)
        {
            LoadingScreen.LoadScene(name);
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}