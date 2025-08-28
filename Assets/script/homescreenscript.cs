using UnityEngine;
using UnityEngine.SceneManagement;
public class homescreenscript : MonoBehaviour
{
    public void play()
    {
        SceneManager.LoadSceneAsync("level1");
    }
    public void exit()
    {
        Application.Quit();
    }
}
