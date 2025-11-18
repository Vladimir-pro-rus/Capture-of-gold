using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResultScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;

    private static List<int> listScors = new List<int>();

    private void Start()
    {
        if (ScoreManager.Counter != null)
        {
            listScors = ScoreManager.Counter.ShowScore();
            Destroy(ScoreManager.Counter.gameObject);
        }
        else 
            return;
        
        UpdateDisplay();
    }

    private void UpdateDisplay() 
    {
        // Проверяем валидность данных
        if (listScors.Count < 2 && textResult != null)
        {
            textResult.text = "Ошибка получения результатов";
            return;
        }

        int player1 = listScors[0];
        int player2 = listScors[1];

        string winnerText = player1 == player2
            ? "Победила дружба!"
            : player1 > player2
            ? "Победил игрок №1!"
            : "Победил игрок №2!";

        textResult.text = $"Итоги:" +
            $"\r\nИгрок 1 набрал {player1} очков" +
            $"\r\nИгрок 2 набрал {player2} очков" +
            $"\r\n\r\n{winnerText}";
    }
}
