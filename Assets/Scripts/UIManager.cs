using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the attempt number, best progress, and the progress bar during the level.
public class UIManager : MonoBehaviour
{
    [SerializeField] TMP_Text attemptText;
    [SerializeField] TMP_Text bestText;
    [SerializeField] Slider progressBar;

    void Start()
    {
        if (GameManager.Instance == null || attemptText == null || bestText == null || progressBar == null)
        {
            Debug.LogError("UIManager: missing GameManager or a UI reference in the Inspector.");
            enabled = false;
            return;
        }

        // These only change on restart, which reloads the scene, so setting them once is enough
        attemptText.text = "Attempt " + GameManager.Attempts;
        bestText.text = "Best: " + Mathf.RoundToInt(GameManager.Instance.Best * 100f) + "%";
    }

    void Update()
    {
        // Progress changes every frame, so reading it directly is simpler than an event
        progressBar.value = GameManager.Instance.Progress;
    }
}