using UnityEngine;

public class gisanteScript : MonoBehaviour
{

    [SerializeField] private Collider2D col;
    [SerializeField] private Rigidbody2D ball;

    private float dañoGuisante = 20;

    private ZombieController zombie;

    private float speed = 5;

    void Start()
    {
        zombie = GameObject.FindGameObjectWithTag("Zombie").GetComponent<ZombieController>();
    }

    void Update()
    {
        ball.transform.position += (Vector3.right * speed) * Time.deltaTime;

        if (transform.position.x > 13)
        {
            Destroy(gameObject);
        }


    }

    void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision.gameObject.layer == 3)
        {
            zombie.zombieDamage(dañoGuisante);
            Destroy(gameObject);
        }
    }

}
