using UnityEngine;

public class ControlePredador : MonoBehaviour
{
    [SerializeField]
    LayerMask layerMask;

    Rigidbody2D rigidbody;
    InputActionJogo inputAction;
    Animator animator;

    float sentido = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (sentido < 0)
        {
            gameObject.transform.localScale = new Vector3(sentido, 1, 1);
        }
        else if (sentido > 0)
        {
            gameObject.transform.localScale = new Vector3(sentido, 1, 1);
        }
        animator.SetBool("ANDANDO", sentido != 0);
    }

    private void FixedUpdate()
    {
        float distancia = 10f;
        Vector2 posicao = transform.position;
        posicao.x -= distancia / 2;
        posicao.y += 2.50f;
        RaycastHit2D colisao = Physics2D.Raycast(posicao, Vector2.right, distancia, layerMask);

        if (colisao.collider != null)
        {
            if (colisao.transform.position.x < transform.position.x)
                sentido = -1;
            else
                sentido = 1;
        }
        else
        {
            sentido = 0;
        }
        rigidbody.linearVelocity = new Vector2(10 * sentido, rigidbody.linearVelocity.y);
    }
}
