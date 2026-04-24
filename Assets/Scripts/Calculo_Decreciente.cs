using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Calculo_Decreciente : MonoBehaviour
{
    public TMP_InputField input_IngresoNumero;
    public TextMeshProUGUI txtResultado;
    public int numeroIngresado;

    // Start is called before the first frame update
    void Start()
    {
        txtResultado.gameObject.SetActive(false);
    }

    public void ShowResult(){
        numeroIngresado = int.Parse(input_IngresoNumero.text);
        numeroIngresado = numeroIngresado - 1;
        input_IngresoNumero.text = numeroIngresado.ToString();
        txtResultado.text = numeroIngresado.ToString();
        txtResultado.gameObject.SetActive(true);
    }

}
