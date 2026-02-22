using UnityEngine;
using UnityEngine.SceneManagement;
 
public class MainMenuUI : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
 
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit (solo funciona en build, no en el editor)");
    }
}