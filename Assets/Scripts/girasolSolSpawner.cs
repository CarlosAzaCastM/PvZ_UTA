using Unity.VisualScripting;
using UnityEngine;

public class girasolSolSpawner : MonoBehaviour
{
    [SerializeField] private GameObject sol;


    void Start()
    {
        InvokeRepeating("generarSol", 10f, Random.Range(20, 24));
    }


    private void generarSol()
    {
        GameObject nuevoSol = Instantiate(sol, transform.position, transform.rotation);
        nuevoSol.GetComponent<SolScript>().tipoSol = SolScript.TipoSol.Girasol;

    } 
}
