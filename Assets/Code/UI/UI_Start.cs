using Code.Utils;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mantiene referencias a todos los elementos de interfaz interactivos
<<<<<<< HEAD
/// y permite navegar por el menú de la escena inicial
/// </summary>
public class UI_Start : Singleton<UI_Start>
{

    #region ATTRIBUTES

    [SerializeField]
    Button startButton;


    #endregion


=======
/// y permite navegar por el menú de la escena inicial 
/// </summary>
public class UI_Start : Singleton<UI_Start>
{
    #region ATTRIBUTES

    [SerializeField]
    Button playButton;

    #endregion

>>>>>>> develop
    #region METHODS

    public void StartGame()
    {
<<<<<<< HEAD
        //Acceder al Manager de la escena para que cambie a escena de juego
=======
        // Acceder al Manager de la escena para que cambie a escena de juego
>>>>>>> develop
        M_Start.Instance.SwitchToGameScene();
    }

    #endregion
}
