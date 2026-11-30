using Code.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Aqui va el enunciado del proposito de esta clase
/// </summary>

public class M_Start : Singleton<M_Start>
{
   #region ATTRIBUTES
   #endregion
   #region METHODS

    public void SwicthToGameScene()
    {
        SceneManager.LoadScene(1);
    }

   #endregion    
}

