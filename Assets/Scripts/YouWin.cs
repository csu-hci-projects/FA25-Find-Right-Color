using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWin : MonoBehaviour
{
    [SerializeField] string playerTag = "Player";

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        TimerManager timer = FindObjectOfType<TimerManager>();
        if (timer != null)
        {
            timer.StopTimer();
        }
        SceneManager.LoadScene("YouWin");
    }
}
