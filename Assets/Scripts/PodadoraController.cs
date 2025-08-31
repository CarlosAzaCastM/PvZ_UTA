using UnityEngine;

public class PodadoraController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool isActive = false;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        if (isActive)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);

            if (transform.position.x > 16f)
            {
                gameObject.SetActive(false);
                isActive = false;

            }
        }
    }

    public void ActivatePodadora()
    {
        if (!isActive)
        {
            isActive = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Plants") || collision.gameObject.layer == LayerMask.NameToLayer("Zombie"))
        {
            if (collision.CompareTag("Zombie") || collision.CompareTag("Guisante") || collision.CompareTag("Girasol"))
            {
                Destroy(collision.gameObject);
                ActivatePodadora();
            }
        }
    }
}