using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque De Variables
    public GameObject[] bloquesColores;
    public bool flag;
    private Coroutine Nombre;

    //Corrutina
    private IEnumerator CRotarAuto()
    {
        CambiarRojo();
        yield return new WaitForSeconds(1.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(1.5f);
        CambiarVerde();
        yield return new WaitForSeconds(1.5f);
        flag = false;
        RotarAuto();
    }
    //Funcion q llama a la Corrutina
    public void RotarAuto()
    {
        if (flag == false)
        {
            //Cambio el flag para evitar un que se repita la entrada
            flag = true;
            Nombre = StartCoroutine(CRotarAuto());
        }
    }



    public void PararModoAuto()
    {
                 
         //Paro Las Corrutinas Activas
         StopAllCoroutines();
            
    }

    public void Detener1Corrutina()
    {
        if (flag == true)
        {   
            //Detener una Corrutina en concreto
            StopCoroutine(Nombre);
            //Buena práctica, vaciar la variable de la corrutina
            (Nombre) = null;
            flag = false;
        }
    }

    public void CambiarRojo()
    {
        //Enciendo el Valor 0 de la Vriable (El Rojo)
        bloquesColores[0].SetActive(true);
        //Apago los otros valores a falso (El Amarillo, y el Verde)
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }

}
