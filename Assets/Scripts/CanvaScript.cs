using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvaScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI solesTxt;

    [SerializeField] LogicScript logic;

    [SerializeField] public GameObject panel; 

    void Update()
    {
        solesTxt.text = logic.getSoles().ToString();
    }

    

}
