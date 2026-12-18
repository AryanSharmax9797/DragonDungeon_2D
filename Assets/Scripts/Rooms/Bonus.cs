using UnityEngine;
using UnityEngine.SceneManagement;

public class Bonus : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string targetScene;               // bonus scene name (leave empty on the exit portal)
    [SerializeField] private bool returnToPreviousScene;       // tick this on the exit portal in the bonus level
    [SerializeField] private Vector3 returnOffset = new Vector3(2f, 0f, 0f); // where player lands relative to this checkpoint when coming back
    [SerializeField] private string playerTag = "Player";

    // Static so the data survives the scene change
    private static string previousScene;
    private static Vector3 previousPosition;
    private static bool hasPendingPosition;

    [RuntimeInitializeOnLoadMethod]
    private static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!hasPendingPosition) return;
        hasPendingPosition = false;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            player.transform.position = previousPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (returnToPreviousScene)
        {
            if (string.IsNullOrEmpty(previousScene))
            {
                Debug.LogWarning("No previous scene stored, can't return.");
                return;
            }
            hasPendingPosition = true;
            SceneManager.LoadScene(previousScene);
        }
        else
        {
            previousScene = SceneManager.GetActiveScene().name;
            previousPosition = transform.position + returnOffset;
            SceneManager.LoadScene(targetScene);
        }
    }
}