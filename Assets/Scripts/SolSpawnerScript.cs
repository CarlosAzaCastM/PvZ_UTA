using UnityEngine;

public class SolSpawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject sol;


    void Start()
    {
        InvokeRepeating("generarSol", 7f, Random.Range(7, 10));
    }

    private void generarSol()
    {
        GameObject nuevoSol = Instantiate(sol, new Vector3(Random.Range(-6.82f, 8.6f), 7.50f, 0), transform.rotation);
        nuevoSol.GetComponent<SolScript>().tipoSol = SolScript.TipoSol.Cielo;  
    } 
}
