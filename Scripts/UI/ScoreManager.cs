using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Counter { get; private set; } // Через этот объект можно обращаться к классу в целом
                                                             // Instance - общепринятое название для синглтона в C#
    [Header("Ссылки на текст")]
    [SerializeField] private TextMeshProUGUI player1ScoreText;
    [SerializeField] private TextMeshProUGUI player2ScoreText;

    [Header("Текущие очки")]
    [SerializeField] private int player1Score;
    [SerializeField] private int player2Score;

    private int _totalCoinsLevel; // Колличество монет в игре

    private void Awake() // Single паттерн для безопасности
    {
        if (Counter == null)
        {
            Counter = this;
            DontDestroyOnLoad(gameObject); // Тут нельзя применять "this", т.к.
                                           // "this" - это ссылка на компонент (Script), а не на GameObject
                                           // "gameObject" — родительский объект, к которому прикреплён скрипт
        }
        else
        {
            Destroy(gameObject);
        }
    } 

    private void Start() => UpdateScoreUI(); // Обновляем счётчик, при запуске игры
    
    public void Initialize (int totalCoins) => _totalCoinsLevel = totalCoins; // Присвоение общего колличества монет

    public List<int> ShowScore() => new List<int> { player1Score, player2Score }; // Для финальной сцены

    // Добавляет счёт
    public void AddScore(int playerNumber, int amount = 1)
    {
        if (playerNumber < 1 || playerNumber > 2)
        {
            Debug.LogError($"Неверный номер игрока: {playerNumber}");
            return;
        }

        switch (playerNumber) // В switch приходит номер игрока
        {
            case 1: // Если номер игрока = 1, то начисляет очки ему
                player1Score += amount;
                break; // После начисления очков останавливает switch
            case 2: // Если номер игрока = 2, то начисляет очки ему
                player2Score += amount;
                break; // После начисления очков останавливает switch
        }
        UpdateScoreUI();
    }

    // Обновляет счётчик очков в игре
    private void UpdateScoreUI()
    {
        if (player1ScoreText != null && player2ScoreText != null)
        {
            player1ScoreText.text = player1Score.ToString();
            player2ScoreText.text = player2Score.ToString();
        }
        else
        {
            Debug.LogError("UI-элементы для отображения счёта не найдены!");
        }
    }

    // Проверка условия окончания игры
    public void CheckGameOver() 
    {
        if (player1Score + player2Score >= _totalCoinsLevel)
            SceneManager.LoadScene("GameOverScene");
    }

}
