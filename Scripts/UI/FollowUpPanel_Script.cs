using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FollowUpPanel_Script : MonoBehaviour
{
    [Header(" нопки меню")]
    [SerializeField] private Button _mainMenu;
    [SerializeField] private Button _exit;

    private void Awake()
    {
        if (_mainMenu != null && _exit != null)
        {
            _mainMenu.onClick.AddListener(() => LoadScene("MainMenu"));
            _exit.onClick.AddListener(ExitGame);
        }
        else
        {
            Debug.LogError("ќдна или обе кнопки не найдены!");
        }
    }

    private void LoadScene(string nameScene)
    {
        if (string.IsNullOrEmpty(nameScene))
        {
            Debug.Log("—цена отсутствует");
            return;
        }
        SceneManager.LoadScene(nameScene);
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
