using UnityEngine;
using UnityEngine.SceneManagement;
public class logicscript_button_also : MonoBehaviour
{
    public GameObject gameover;
    public void Gameover()
    {
        gameover.SetActive(true);
    }
    public void play_again()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reload
    }
    public void main_menu()
    {
        SceneManager.LoadSceneAsync("homescreen");
    }
}
