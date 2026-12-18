using UnityEngine;
using UnityEngine.SceneManagement;

public class EndRoom : MonoBehaviour
{
    [SerializeField] private AudioClip finishSound;   // optional
    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered || !collision.CompareTag("Player")) return;
        triggered = true;

        if (finishSound != null && SoundManager.instance != null)
            SoundManager.instance.PlaySound(finishSound);

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}