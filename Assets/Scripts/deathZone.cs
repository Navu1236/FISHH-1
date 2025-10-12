using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DeathZone : MonoBehaviour
{
    [Tooltip("Time (in seconds) before the scene reloads after entering the death zone")]
    public float reloadDelay = 2f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object is on the "Blob" layer
        if (other.gameObject.layer == LayerMask.NameToLayer("Blob"))
        {
            StartCoroutine(HandleDeath());
        }
    }

    private IEnumerator HandleDeath()
    {
        Time.timeScale = 0f; // Pause the game
        yield return new WaitForSecondsRealtime(reloadDelay); // Wait without being affected by timescale
        Time.timeScale = 1f; // Resume
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload current scene
    }
}
