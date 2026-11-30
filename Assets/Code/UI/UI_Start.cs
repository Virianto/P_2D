using Code.Utils;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Aqui va el enunciado del proposito de esta clase
/// </summary>

public class UI_Start : Singleton<UI_Start>
{
    #region ATTRIBUTES

    [SerializeField]
    Button playButton;

   #endregion

    public void StartGame()
    {
        M_Start.Instance.SwicthToGameScene();
    }

   #region METHODS
   #endregion    
}

