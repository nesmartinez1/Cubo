using UnityEngine;
using UnityEngine.SceneManagement;

// Owns the game state: attempts, level progress, best score, restarting, and winning.
public class GameManager : MonoBehaviour
{
    // The GameManager of the currently loaded level.
    public static GameManager Instance { get; private set; }

    // Number of the current attempt, starting at 1.
    // Static so the count survives the scene reload on each restart
    public static int Attempts { get; private set; } = 1;

    [SerializeField] Transform player;
    [SerializeField] Transform finish;
    [SerializeField] float restartDelay = 0.6f;
    // Name must match the scene file exactly
    [SerializeField] string winSceneName = "WinScene";

    const string BestKey = "BestProgress";
    float startX;

    // Furthest progress ever reached, from 0 to 1, saved between sessions.
    public float Best => PlayerPrefs.GetFloat(BestKey, 0f);

    // How far the player is through the level, from 0 (start) to 1 (finish).
    public float Progress
    {
        get
        {
            float length = finish.position.x - startX;
            // Avoid dividing by zero if the finish was placed at or behind the start
            if (length <= 0f)
            {
                return 0f;
            }
            return Mathf.Clamp01((player.position.x - startX) / length);
        }
    }

    void Awake()
    {
        // No DontDestroyOnLoad: each reload brings a fresh manager wired to the new scene's objects
        Instance = this;

        if (player == null || finish == null)
        {
            Debug.LogError("GameManager: assign Player and Finish in the Inspector.");
            enabled = false;
            return;
        }
        startX = player.position.x;
    }

    void OnEnable()
    {
        PlayerController.Died += HandleDeath;
        PlayerController.Finished += HandleWin;
    }

    void OnDisable()
    {
        // Static events outlive the scene, so stale subscribers must be removed
        PlayerController.Died -= HandleDeath;
        PlayerController.Finished -= HandleWin;
    }

    void HandleDeath()
    {
        SaveBest(Progress);
        Attempts++;
        Invoke(nameof(Restart), restartDelay);
    }

    void HandleWin()
    {
        SaveBest(1f);
        // Short pause so the player sees they touched the finish before the screen changes
        Invoke(nameof(LoadWinScene), restartDelay);
    }

    void SaveBest(float progress)
    {
        if (progress > Best)
        {
            PlayerPrefs.SetFloat(BestKey, progress);
            PlayerPrefs.Save();
        }
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void LoadWinScene()
    {
        // A scene missing from Build Profiles would throw; restarting keeps the game playable instead
        if (!Application.CanStreamedLevelBeLoaded(winSceneName))
        {
            Debug.LogError("GameManager: '" + winSceneName + "' is not in the Build Profiles scene list.");
            Restart();
            return;
        }
        SceneManager.LoadScene(winSceneName);
    }

    // Starts the attempt count over at 1, used when playing again after a win.
    public static void ResetAttempts()
    {
        Attempts = 1;
    }
}