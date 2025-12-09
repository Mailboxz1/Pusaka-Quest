using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("CutsceneOpening");
    }

    public void Credit()
    {
        SceneManager.LoadScene("Credits");
    }
}
