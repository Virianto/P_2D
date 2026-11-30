using Code.Utils;
using UnityEngine.SceneManagement;

/// <summary>
/// Aplica los cambios de configuración seleccionados en el menú
/// y permite navegar hacia la escena de juego
/// </summary>
public class M_Start : Singleton<M_Start>
{

   
    #region ATTRIBUTES



    #endregion



    #region ATTRIBUTES


    #endregion


    #region METHODS

    public void SwitchToGameScene()
    {

        //Accedo a SceneManager y solicito que cargue la escena de juego por índice

        // Accedo a SceneManager y solicito que cargue la escena de juego por índice

        SceneManager.LoadScene(1);
    }

    #endregion
}
