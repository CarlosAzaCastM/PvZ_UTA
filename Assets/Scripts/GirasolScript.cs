using UnityEngine;

public class GirasolScript : PlantsScript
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
