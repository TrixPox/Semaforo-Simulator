using UnityEngine;

public class AbrirMenu : MonoBehaviour
{
    //Variables Aquí

    public bool estaAbierto = false;
    //"=" Significa "asignar"
    public GameObject panelMenu;

    public void AbrirMenuOpciones()
    {
        //Doble "=" Significa "comprobar"
        if (estaAbierto == true)
        {
            //Aquí sale si SI se cumple el if
             //Cambio el valor del Bool
              estaAbierto = false;
             //Desactivo el GameObject
              panelMenu.SetActive(false);
             //Mando mensaje a la consola
              Debug.Log("El menu esta cerrado");

        }
        //Aquí sale si NO se cumple el if
        else
        {
            //Cambio el valor del Bool
             estaAbierto = true;
            //Activo el GameObject
             panelMenu.SetActive(true);
            //Mando mensaje a la consola
             Debug.Log("El menu esta abierto");
        }
    }

}
