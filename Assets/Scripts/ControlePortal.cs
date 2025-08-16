using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlePortal : MonoBehaviour
{
    [SerializeField]
    string Cena;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Cena == "Vitoria")
            {
                Destroy(GameObject.FindGameObjectWithTag("Principal"));
            }
            SceneManager.LoadScene(Cena);
        }
    }
}
  