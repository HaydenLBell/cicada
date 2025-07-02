using UnityEngine;

namespace hb.Cicada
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