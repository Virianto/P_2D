using Code.Utils;
using UnityEngine.SceneManagement;

/// <summary>
/// Aplica los cambios de configuración seleccionados en el menú
/// y permite navegar hacia la escena de juego
/// </summary>
public class M_Start : Singleton<M_Start>
{
<<<<<<< HEAD
   
    #region ATTRIBUTES



    #endregion


=======
    #region ATTRIBUTES


    #endregion

>>>>>>> develop
    #region METHODS

    public void SwitchToGameScene()
    {
<<<<<<< HEAD
        //Accedo a SceneManager y solicito que cargue la escena de juego por índice
=======
        // Accedo a SceneManager y solicito que cargue la escena de juego por índice
>>>>>>> develop
        SceneManager.LoadScene(1);
    }

    #endregion
}
