using UnityEngine;

public class zombieSpawnScript : MonoBehaviour
{
    [SerializeField] private GameObject zombie;

    public Transform[] puntosDeInstancia;

     private float zombieSpawnRate = 10;

    private bool tiempoInicialPasado = false;

    private float tiempoInicial = 10f;

    [SerializeField] private float spawnTimer = 0;



     void Update()
    {
        if (!tiempoInicialPasado)
        {
            tiempoInicial -= Time.deltaTime;
            if (tiempoInicial <= 0f)
            {
                invocarZombie();
                tiempoInicialPasado = true;
            }
            return;
        }

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= zombieSpawnRate)
        {
            invocarZombie();
            spawnTimer = 0f;
        }
    }



    private void invocarZombie()
    {
        int randomIndex = Random.Range(0, puntosDeInstancia.Length);

        Instantiate(zombie, puntosDeInstancia[randomIndex].position, transform.rotation);
    }
    
}
