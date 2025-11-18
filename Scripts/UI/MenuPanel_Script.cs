using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameManager;

public class MenuPanel : MonoBehaviour
{
    //public static MenuPanel PanelController;

    [Header(" нопки меню")]
    [SerializeField] private Button _singleGame;
    [SerializeField] private Button _multiGame;
    [SerializeField] private Button _exit;

    private void Awake()
    {
        if (_singleGame != null && _multiGame != null && _exit != null)
        {
            _singleGame.onClick.AddListener(() => {
                CurrentGameMode = GameMode.SinglePlayer;
                LoadScene("PlayScene");
            });
            _multiGame.onClick.AddListener(() => {
                CurrentGameMode = GameMode.Multiplayer;
                LoadScene("PlayScene");
            });
            _exit.onClick.AddListener(ExitGame);
        }
        else
        {
            Debug.LogError("ќдна или несколько кнопок не найдены!");
        }
    }

    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.Log("—цена отсутствует");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }

    private void ExitGame()
    {
#if UNITY_EDITOR 
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif    
    }
}
