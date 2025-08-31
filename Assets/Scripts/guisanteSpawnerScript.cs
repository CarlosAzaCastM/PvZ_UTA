using UnityEngine;

public class GuisanteSpawnerScript : MonoBehaviour
{
    [SerializeField]
    private GameObject guisante;

    private float spawnRateGuisante = 2;
    private float timer = 0;

    public LayerMask capaDetectable;

    void Update()
    {

        detectarZombie();
    }

    public void detectarZombie()
    {
        if (transform.position.x > 6.70)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 1, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 1, Color.red);
            if (hit.collider != null)
            {
               spawnerGuisante();
            }
        }
        else if (transform.position.x > 5.20)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 2, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 2, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
        else if (transform.position.x > 3.64)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 4, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 4, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
        else if (transform.position.x > 1.60)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 5.5f, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 5.5f, Color.red);
            if (hit.collider != null)
            {
               spawnerGuisante();
            }
        }
        else if (transform.position.x > -0.10)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 7, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 7, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
        else if (transform.position.x > -1.80f)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 9.5f, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 9.5f, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
        else if (transform.position.x > -4.20f)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 12, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 12, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
        else if (transform.position.x > -6)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 13.5f, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 13.5f, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
        else if (transform.position.x > -7.9f)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 15.5f, capaDetectable);
            Debug.DrawRay(transform.position, Vector2.right * 15.5f, Color.red);
            if (hit.collider != null)
            {
                spawnerGuisante();
            }
        }
    }

    private void spawnerGuisante()
    {
        if (timer < spawnRateGuisante)
        {
            timer += Time.deltaTime;
        }
        else
        {
            Instantiate(guisante, transform.position, transform.rotation);
            timer = 0;
        }
    }
}
