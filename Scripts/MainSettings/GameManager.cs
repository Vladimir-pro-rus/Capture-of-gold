using System.Collections;
using System.Collections.Generic;
using System.Linq;
//using UnityEditor.Timeline.Actions;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager administrator { get; private set; } // Работает так:
                                                                  // Когда создаётся объект внутри первый раз,
                                                                  // то он сразу имеет этот скрипт
                                                                  // и сам присваимает себе главенство.
                                                                  // Все последующе созданные объекты, имеющие этот скрипт -
                                                                  // - будут уничтожены. 
    [Header("Игровые настройки")]
    [SerializeField] private int _currentPlayer = 1; // Текущий игрок
    [SerializeField] private int _movesLeft = 3; // Осталось ходов
    public TurnDisplay turnDisplay; // Oтвечает за обновление текста на экране


    [Header("ИИ второго игрока")]
    public GameObject AIAgentObj;

    // Публичные свойства для безопасного доступа
    public int CurrentPlayer => _currentPlayer;
    public int Moves // Количество доступных ходов
    {
        get => _movesLeft;
        set => _movesLeft = Mathf.Max(value, 0); // Защита от отрицательных значений
    }

    public enum GameMode { SinglePlayer, Multiplayer } // Перечисление с возможными режимами игры
    public static GameMode CurrentGameMode { get; set; } // Установленный режим игры (выбирается в меню)

    private bool isAIActive = false; // Тормозит ИИ от бесконечных ходов в корутине DelayAndExecuteAIAction

    private void Awake()
    {
        // Реализация паттерна Singleton
        if (administrator != null && administrator != this) // Если объект существует, но не равен этому (первому), то...
        {
            Destroy(gameObject); // Уничтожаем дубликаты
            return;
        }

        administrator = this;
        //DontDestroyOnLoad(gameObject); // Опционально, если нужно сохранять между сценами
    }

    void Start()
    {
        // Сначала инициализируем ход игрока
        StartPlayerTurn(_currentPlayer);

        // Затем находим и обновляем интерфейс
        turnDisplay = FindObjectOfType<TurnDisplay>();

        // Принудительное обновление при старте
        if (turnDisplay != null)
        {
            turnDisplay.UpdateDisplay();
        }
        else
        {
            Debug.LogError("TurnDisplay не найден в сцене!");
        }

        if (CurrentGameMode == GameMode.SinglePlayer && AIAgentObj != null)
        {
            AIAgentObj.SetActive(true);
        }
        else
            Debug.Log("Отсутствует объект ИИ, или выбран некоректный режим игры");
    }

    void Update()
    {
        if (CurrentGameMode == GameMode.SinglePlayer && CurrentPlayer == 2 && AIAgent.Instance != null && !isAIActive)
        {
            StartCoroutine(DelayAndExecuteAIAction()); // Решение через корутины для создания видимости раздумий ИИ
            isAIActive = true;
        }
    }

    void StartPlayerTurn(int player)
    {
        _movesLeft = Random.Range(1, 4);
        //Debug.Log($"Игрок {player} начинает ход. Доступно ходов: {_movesLeft}");

        // Добавляем принудительное обновление интерфейса
        if (turnDisplay != null)
            turnDisplay.UpdateDisplay();
        
    }

    // Уменьшаем счётчик ходов, при передвижении игрока
    public void UseMove()
    {
        _movesLeft--;
        if (turnDisplay != null)
        turnDisplay.UpdateDisplay(); // Вызов принудительного обновления счётчика ходов игроков

        if (_movesLeft <= 0)
        {
            SwitchPlayer();
            StartPlayerTurn(_currentPlayer);
        }
    }

    // Метод для перехода к следующему игроку
    public void SwitchPlayer()
    {
        _currentPlayer = (_currentPlayer == 1) ? 2 : 1;
        Debug.Log($"Ход переходит к игроку {_currentPlayer}");
    }

    // Проверка, может ли юнит быть выбран текущим игроком
    public bool CanSelectUnit(int playerID)
    {
        return _currentPlayer == playerID; // Сравниваем с текущим игроком
    }

    // Корутина обеспечивающая задержку перед ходом ИИ (для видимости принятия решения и стабильности обработки ходов ИИ)
    IEnumerator DelayAndExecuteAIAction()
    {
        yield return new WaitForSeconds(1f); // Задержка перед дальнейшим выполнением кода
        AIAgent.Instance.ExecuteAIAction();
        isAIActive = false;
    }
}

