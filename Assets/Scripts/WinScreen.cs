using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Win scene logic: shows how many attempts it took and restarts the game.
public class WinScreen : MonoBehaviour
{
    [SerializeField] TMP_Text attemptsText;
    // Name must match the level's scene file exactly
    [SerializeField] string levelSceneName = "SampleScene";

    void Start()
    {
        if (attemptsText != null)
        {
            attemptsText.text = GameManager.Attempts + " attempts";
        }
    }

    // Hooked to the Play Again button. Resets attempts and reloads the level.
    public void PlayAgain()
    {
        if (!Application.CanStreamedLevelBeLoaded(levelSceneName))
        {
            Debug.LogError("WinScreen: '" + levelSceneName + "' is not in the Build Profiles scene list.");
            return;
        }
        GameManager.ResetAttempts();
        SceneManager.LoadScene(levelSceneName);
    }
}