using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public static int mode = 0;

    public void PlayGame(int newMode)
    {
        mode = newMode;
        SceneManager.LoadScene(1);
    }
}