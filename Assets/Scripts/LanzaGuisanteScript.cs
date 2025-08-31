using UnityEngine;

public class LanzaGuisanteScript : PlantsScript
{
    void Start()
    {
        plantaVida = 300;
    }

    void Update()
    {
         if (plantaVida <= 0)
        {
            Destroy(gameObject);
        }
    }
}
