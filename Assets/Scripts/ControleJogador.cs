using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControleJogador : MonoBehaviour
{
    [SerializeField]
    LayerMask layerMask;

    [SerializeField]
    AudioClip audioPassos, audioDestruir;

    [SerializeField]
    Image energia;

    [SerializeField]
    public string cutsceneName = "Animation Clip_All_009";

    Rigidbody2D rigidBody;
    InputActionJogo inputAction;
    Animator animator;
    AudioSource audioSource;

    float sentido = 0;
    bool pulo = false;

    public Vector2 posCheck;

    public string scene;

    private void Awake()
    {
        scene = SceneManager.GetActiveScene().name;
        audioSource = GetComponent<AudioSource>();
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        inputAction = new InputActionJogo();
    }

    private void OnEnable()
    {
        inputAction.Enable();
    }

    private void OnDisable()
    {
        inputAction.Disable();
    }

    void Start()
    {
        posCheck = transform.position;
        //Pega a posição do GameObject, que nesse caso é o jogador
    }

    void Update()
    {
        if (scene != SceneManager.GetActiveScene().name)
        {
            posCheck = transform.position;
            scene = SceneManager.GetActiveScene().name;
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName(cutsceneName))
        {
            animator.SetBool("ANDANDO", true);  
            audioSource.PlayOneShot(audioPassos);       
        }

        sentido = inputAction.Jogo.Mover.ReadValue<float>();
        if (sentido < 0)
        {
            sentido = -1;
            gameObject.transform.localScale = new Vector3(sentido, 1, 1);
        }
        else if (sentido > 0)
        {
            sentido = 1;
            gameObject.transform.localScale = new Vector3(sentido, 1, 1);
        }

        if (!audioSource.isPlaying && sentido != 0 && animator.GetBool("NOCHAO"))
            audioSource.PlayOneShot(audioPassos);

        animator.SetBool("ANDANDO", animator.GetBool("NOCHAO") && sentido != 0);

        if (inputAction.Jogo.Pular.WasPressedThisFrame() && animator.GetBool("NOCHAO"))
        {
            pulo = true;
        }

        //A principal dferença entre os dois acaba sendo ReadValue<float>() e o WasPressedThisFrame(), o primeiro retorna um valor entre 0 e 1 ao pressionar o botão, o segundo retorna true no frame ao pressionar
        //Com o primeiro método, o personagem pode pular sem estar no chão, estando numa parede por exemplo
    }

    void FixedUpdate()
    {
        rigidBody.linearVelocity = new Vector2(10 * sentido, rigidBody.linearVelocity.y);
        if (pulo)
        {
            rigidBody.AddForce(new Vector2(0, 20), ForceMode2D.Impulse);
            pulo = false;
        }
        Collider2D colisor = Physics2D.OverlapCircle(transform.position, 0.05f, layerMask);
        if (colisor != null)
        {
            if (colisor.CompareTag("Chao"))
            {
                animator.SetBool("NOCHAO", true);
            }
            else if (colisor.CompareTag("Adversario"))
            {
                Destroy(colisor.gameObject);
                rigidBody.AddForce(new Vector2(0, 15), ForceMode2D.Impulse);
                audioSource.PlayOneShot(audioDestruir);
            }
        }
        else
        {
            animator.SetBool("NOCHAO", false);
            animator.SetTrigger("PULAR");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Destroy(collision.gameObject);
            energia.fillAmount += 0.05f;
        }
        else if (collision.CompareTag("Checkpoint"))
        {
            posCheck = collision.transform.position;
            collision.gameObject.GetComponent<Animator>().SetTrigger("ACIONAR");
            Destroy(collision.gameObject.GetComponent<BoxCollider2D>());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Adversario"))
        {
            energia.fillAmount -= 0.10f;
            if (energia.fillAmount == 0)
            {
                Destroy(GameObject.FindGameObjectWithTag("Principal"));
                SceneManager.LoadScene("GameOver");               
            }
            else
            {
                transform.position = posCheck;
            }
        }
    }
}
