using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    //Hola Caracola, Esto es pa' ir al Juego desde en menú XD
    public void IrGameplay()
    {
        SceneManager.LoadScene("Videojogo");
    }

    //Hola Caracola, Esto es pa' ir al Juego desde en menú XD
    public void IrMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
