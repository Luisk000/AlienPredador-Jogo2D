using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlePortalApagar : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            SceneManager.LoadScene("Fase 1");
        }
    }
}
