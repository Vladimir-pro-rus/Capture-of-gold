using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class AIAgent : MonoBehaviour
{
    public static AIAgent Instance { get; private set; }
    public PriorityManager priorityManager;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Инициализация priorityManager
        priorityManager = GetComponent<PriorityManager>();
        if (priorityManager == null)
        {
            priorityManager = gameObject.AddComponent<PriorityManager>();
        }
    }

    internal void ExecuteAIAction()
    {
        // Получаем все доступные юниты ИИ
        List<UnitController> aiUnits = GetAIUnits();
        if (aiUnits.Count == 0) return;

        // Добавляем проверку на null для priorityManager
        if (priorityManager == null)
        {
            Debug.LogError("PriorityManager не инициализирован");
            return;
        }
        // Определяем приоритетное действие
        string priorityAction = priorityManager.DeterminePriorityAction(aiUnits);
        Debug.Log($"Приоритетное действие: {priorityAction}");

        switch (priorityAction)
        {
            case "Высадка первого пирата":
                HandleLandingPriority();
                break;
            case "Сбор монет":
                HandleCollectCoinsPriority(aiUnits);
                break;
            case "Блокировка противника":
                HandleBlockEnemyPriority(aiUnits);
                break;
            case "Защита корабля":
                HandleProtectShipPriority(aiUnits);
                break;
            default:
                // Если приоритет не распознан — выбираем случайный юнит
                UnitController selectedUnit = aiUnits[Random.Range(0, aiUnits.Count)];
                UnitMovementController.Instance.SelectUnit(selectedUnit);
                List<HexCell> possibleMoves = GetPossibleMoves(selectedUnit);
                if (possibleMoves.Count > 0)
                {
                    HexCell targetCell = possibleMoves[Random.Range(0, possibleMoves.Count)];
                    UnitMovementController.Instance.TryMoveUnit(targetCell);
                }
                else
                {
                    GameManager.administrator.SwitchPlayer();
                }
                break;
        }
    }

    // Обработка приоритета высадки пиратов
    private void HandleLandingPriority()
    {
        // Находим корабль игрока №2
        ShipController selectedShip = FindPlayerShip();
        if (selectedShip == null)
        {
            // Если корабль не найден, передаём ход
            GameManager.administrator.SwitchPlayer();
            Debug.Log("Корабль игрока под управлением ИИ не был найден");
            return;
        }

        // Проверяем, может ли корабль выполнить высадку
        if (selectedShip.CheckLandNearby(selectedShip.CurrentCell, 0.6f))
        {
            bool itsAI = true; // Обратное присваивание в false не произвожу, т.к. переменная исчезнет после цикла "if", а в "DeployPirate", она = false, как база
            Debug.Log("Пытаемся высадить пирата");

            // Высаживаем пирата
            PointerEventData eventData = new PointerEventData(EventSystem.current);
            selectedShip.OnPointerDown(eventData);
            
            selectedShip.DeployPirate(itsAI); // Метод самой высадки пирата
            DeployButtonManager.ButtonController.DisablingButton(); // Отключаем кнопку вручную, т.к. при создании пирата происходит не нажатие на подсветку, а указание клетки высадки
            GameManager.administrator.UseMove(); // Обновляет систему счётчика и т.д 
            return;
        }

        // Если высадка невозможна, проверяем возможность движения к суше
        List<HexCell> possibleMoves = GetPossibleMoves(selectedShip);
        HexCell targetCell = FindNearestLand(possibleMoves, selectedShip.CurrentCell, selectedShip); /// Проблема тут. В том, что в "targetCell" приходит null 

        if (targetCell != null)
        {
            Debug.Log("Двигаемся к ближайшей суше");
            UnitMovementController.Instance.SelectUnit(selectedShip);
            UnitMovementController.Instance.TryMoveUnit(targetCell);
            return;
        }

        // Если движение к суше тоже невозможно, то проверяем другие приоритеты
        List<UnitController> aiUnits = GetAIUnits();
        string nextPriority = priorityManager.DeterminePriorityAction(aiUnits);

        switch (nextPriority)
        {
            case "Сбор монет":
                HandleCollectCoinsPriority(aiUnits);
                break;
            case "Блокировка противника":
                HandleBlockEnemyPriority(aiUnits);
                break;
            case "Защита корабля":
                HandleProtectShipPriority(aiUnits);
                break;
            default:
                // Если все действия невозможны - пропускаем ход
                GameManager.administrator.SwitchPlayer();
                break;
        }
    }

    // Метод поиска корабля игрока
    private ShipController FindPlayerShip()
    {
        List<UnitController> aiUnits = GetAIUnits();
        return aiUnits.OfType<ShipController>().FirstOrDefault();
    }

    // Находит ближайшую сушу среди возможных ходов
    private HexCell FindNearestLand(List<HexCell> possibleMoves, HexCell startCell, ShipController ship)
    {
        // Находим ближайшую клетку суши в радиусе
        HexCell targetLandCell = FindClosestLandCell(startCell);
        if (targetLandCell == null) return null;

        // Создаём луч от текущей клетки к целевой
        Vector3 startPosition = startCell.transform.position;
        Vector3 targetPosition = targetLandCell.transform.position;
        Ray ray = new Ray(startPosition, (targetPosition - startPosition).normalized);


        // Если метод Raycast класса Physics обнаружит пересечение луча (ray) с каким-либо объектом в сцене,
        // то сохранить информацию о столкновении в переменную hit и выполнить код, который находится внутри блока if
        RaycastHit hit; // Переменная в которой будет содержаться столкновение
        if (Physics.Raycast(ray, out hit))
        {
            HexCell hitCell = hit.collider.GetComponent<HexCell>(); // Записываем в "hitCell" клетку с компонентом HexCell, которая столкнулась с лучём

            // Ищем первую доступную морскую клетку на пути
            while (hitCell != null && hitCell != startCell)
            {
                if (hitCell.Type == HexCell.CellType.Sea &&
                    ship.CanMoveTo(hitCell))
                {
                    return hitCell;
                }

                // Двигаемся дальше по лучу
                ray = new Ray(hitCell.transform.position, (targetPosition - hitCell.transform.position).normalized);
                if (!Physics.Raycast(ray, out hit)) break;
                hitCell = hit.collider.GetComponent<HexCell>();
            }
        }

        return null;
    }

    private HexCell FindClosestLandCell(HexCell startCell)
    {
        float minDistance = float.MaxValue;
        HexCell closestLand = null;

        // Перебираем все клетки в радиусе
        foreach (HexCell cell in GridGenerator.GridInstance.allCells)
        {
            if (cell.Type == HexCell.CellType.Land)
            {
                float distance = Vector3.Distance(startCell.transform.position, cell.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestLand = cell;
                }
            }
        }

        return closestLand;
    }

    // Обработчики для других приоритетов (примерные реализации)
    private void HandleCollectCoinsPriority(List<UnitController> aiUnits)
    {
        // 1. Получаем все ячейки с монетами
        List<HexCell> cellsWithCoins = GetCellsWithCoins();
        if (cellsWithCoins.Count == 0)
        {
            Debug.Log("Монет на карте нет");
            return;
        }

        // 2. Получаем всех высаженных пиратов
        List<PirateController> deployedPirates = GetDeployedPirates();
        if (deployedPirates.Count == 0)
        {
            Debug.Log("Высаженных пиратов нет");
            return;
        }

        // 3. Находим ближайшую монету для каждого пирата и выбираем ближайшую монету в целом
        PirateController closestPirate = null;
        HexCell closestCoinCell = null;
        float minDistance = float.MaxValue;

        foreach (var pirate in deployedPirates)
        {
            foreach (var cell in cellsWithCoins)
            {
                float distance = Vector3.Distance(pirate.transform.position, cell.transform.position);
                if (distance < minDistance) // Если условие выполняется, что данные о ближайших целях перезаписываются
                {
                    minDistance = distance;
                    closestPirate = pirate;
                    closestCoinCell = cell;
                }
            }
        }

        if (closestPirate == null || closestCoinCell == null)
        {
            Debug.Log("Ближайшую монету найти не удалось");
            return;
        }

        Debug.Log($"Ближайший пират {closestPirate.name} движется к монете на клетке {closestCoinCell.name}");

        // 4. Проверяем возможные ходы для пирата
        List<HexCell> possibleMoves = GetPossibleMoves(closestPirate);
        if (possibleMoves.Count == 0)
        {
            Debug.Log("Пират не может двигаться");
            return;
        }

        // 5. Выбираем ближайший возможный ход в направлении цели
        HexCell targetCell = FindNearestMove(closestPirate, closestCoinCell, possibleMoves);
        if (targetCell == null)
        {
            Debug.Log("Путь к монете не найден");
            return;
        }

        // 6. Двигаем пирата к монете
        UnitMovementController.Instance.SelectUnit(closestPirate);
        UnitMovementController.Instance.TryMoveUnit(targetCell);
    }

    // Вспомогательные методы
    private List<HexCell> GetCellsWithCoins()
    {
        return FindObjectsOfType<Coin>()
            .Select(coin => coin.GetComponentInParent<HexCell>())
            .Where(cell => cell != null)
            .ToList();
    }

    // Получает всех высаженных пиратов второго игрока
    private List<PirateController> GetDeployedPirates()
    {
        return FindObjectsOfType<PirateController>()
            .Where(p => p.owner.playerID == 2)
            .ToList();
    }

    // Находит ближайший возможный ход по пути к цели
    private HexCell FindNearestMove(PirateController pirate, HexCell targetCell, List<HexCell> possibleMoves)
    {
        float minDistance = float.MaxValue;
        HexCell bestMove = null;

        // Поиск лучшего хода
        foreach (HexCell cell in possibleMoves)
        {
            float distance = Vector3.Distance(cell.transform.position, targetCell.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                bestMove = cell;
            }
        }

        if (bestMove != null && pirate.CanMoveTo(bestMove)) // Если лучший ход найден и доступен, возвращаем его
            return bestMove;

        // Определяем соседей для целевой клетки и проверяем их на возможность хода
        List<HexCell> neighborsCells = GetNeighbourCells(bestMove);
        foreach(HexCell bestMoveTwo in neighborsCells)
            if (possibleMoves.Contains(bestMoveTwo) && pirate.CanMoveTo(bestMoveTwo))
                return bestMoveTwo;

        // Если ни одна из клеток недоступна, возвращаем null
        return null;
    }

    private List<HexCell> GetNeighbourCells(HexCell cell)
    {
        // Логика будет выглядлеть так:
        // 1) Правим создание подсветки таким образом, чтобы она создавалась не как отдельный объект в сцене,
        // а становилась дочерним объектом той клетки к которой она относится;
        // 2) Исходя из п.1, определяем клетки в радиусе от переданной сюда "cell", которые так же, имеют своим
        // дочерним объектом, объект "highlight";
        // 3)Все найденные клетки возвращаем обратно, как возможные к ходу
        List<HexCell> variosMove = new List<HexCell>();

        var radius = 0.6f;
        var neighboursCells = UnitMovementController.Instance.GetCellsInRadius(cell, radius); // Создаёт сферу, находит и возвращает все объекты имеющие Collider в радиусе этой сферы

        foreach (HexCell neighbourCells in neighboursCells)
        {
            if (neighbourCells != null && neighbourCells.GetComponentInChildren<HighlightController>() != null)
                variosMove.Add(neighbourCells);
        }

        return variosMove;
    }

    private void HandleBlockEnemyPriority(List<UnitController> aiUnits)
    {
        // Логика для блокировки противника
    }

    private void HandleProtectShipPriority(List<UnitController> aiUnits)
    {
        // Логика для защиты корабля
    }

    // Возвращает список юнитов, которые имеют "UnitController", или наследуются от него и принадлежат игроку №2
    private List<UnitController> GetAIUnits() // В дальнейшем это нужно вынести в кеш для разового выполнения и работой с этим списком
                                              // Это нужно, т.к. "FindObjectsOfType" - затратная для памяти операция
    {
        // Получаем все юниты второго игрока 
        return FindObjectsOfType<UnitController>()
            .Where(u => u.owner.playerID == 2)
            .ToList();
    }

    // Возвращает список возможных вариантов ходов для юнита (переданного в этот метод)
    private List<HexCell> GetPossibleMoves(UnitController unit)
    {
        float moveRadius = 0.5f;
        return UnitMovementController.Instance
            .GetCellsInRadius(unit.CurrentCell, moveRadius)
            .Where(cell => unit.CanMoveTo(cell))
            .ToList();
    }

}


public class PriorityManager : MonoBehaviour
{
    public string DeterminePriorityAction(List<UnitController> aiUnits)
    {
        float landingPriority = CalculateLandingPriority(aiUnits);
        float collectCoinsPriority = CalculateCollectCoinsPriority();
        float blockEnemePriority = CalculateBlockEnemePriority();
        float protectShipPriority = CalculateProtectShipPriority();

        float maxPriority = Mathf.Max(landingPriority, collectCoinsPriority, blockEnemePriority, protectShipPriority);

        if (maxPriority == landingPriority)
            return "Высадка первого пирата";
        else if (maxPriority == collectCoinsPriority)
            return "Сбор монет";
        else if (maxPriority == blockEnemePriority)
            return "Блокировка противника";
        else
            return "Защита корабля";
    }

    // Расчитывает приоритет на высадку пиратов
    private float CalculateLandingPriority(List<UnitController> aiUnits)
    {
        float basePriority = 9.5f;
        
        // Проверяем наличие высаженных пиратов
        List<PirateController> deployedPirates = GetDeployedPirates();
        if (deployedPirates.Count == 0)
            return basePriority; // Если пиратов ещё нет на суше, приоритет высадки максимальный
        else if (deployedPirates.Count == 1)
            return basePriority * 0.75f;
        else if (deployedPirates.Count == 2)
            return basePriority * 0.5f;
        else if (deployedPirates.Count == 3)
            return basePriority * 0.25f;

        return basePriority;
    }

    // Расчитывает приоритет сбора монет исходя их их стоимости
    private float CalculateCollectCoinsPriority()
    {
        float basePriority = 8.0f;
        int nearCoinsCount = CountNearCoins();

        // Учитываем количество монет при расчёте приоритета
        basePriority += nearCoinsCount * 0.5f; // коэффициент можно настроить

        // Этот блок пока что не имеет смысла, т.к. его суть заключается в повышении коэф., если стоимость монеты больше 1 очко
        //List<Coin> coins = FindObjectsOfType<Coin>().ToList();
        //foreach (Coin coin in coins)
        //{
        //    if (coin.Value > 2)
        //        basePriority *= 1.5f;
        //}

        return basePriority;
    }

    // Расчитывает приоритет в блокировке юнитов оппонента
    private float CalculateBlockEnemePriority() 
    { 
        float basePriority = 6.5f;

        return basePriority;

    }

    // Расчитывает приоритет в защите корабля
    private float CalculateProtectShipPriority() 
    {
        float basePriority = 5.0f;

        return basePriority;
    }

    #region Утлиты

    // Получает всех высаженных пиратов
    private List<PirateController> GetDeployedPirates() // В дальнейшем это нужно вынести в кеш для разового выполнения и работой с этим списком
                                                        // Это нужно, т.к. "FindObjectsOfType" - затратная для памяти операция
    {
        return FindObjectsOfType<PirateController>()
            .Where(p => p.owner.playerID == 2)
            .ToList();
    }

    // Подсчитывает монеты рядом
    private int CountNearCoins()
    {
        // Получаем список высаженных пиратов
        List<PirateController> deployedPirates = GetDeployedPirates();

        // Устанавливаем радиус поиска монет (можно сделать его параметром или константой)
        float searchRadius = 1.0f; // задайте нужный радиус поиска

        // Переменная для подсчёта общего количества монет
        int totalCoinCount = 0;

        // Проходим по каждому пирату и ищем монеты в радиусе от его позиции
        foreach (var pirate in deployedPirates)
        {
            // Находим все коллайдеры в радиусе от позиции пирата
            Collider[] hitColliders = Physics.OverlapSphere(pirate.transform.position, searchRadius);

            // Проверяем каждый найденный коллайдер на наличие компонента Coin
            foreach (var hit in hitColliders)
            {
                Coin coin = hit.GetComponent<Coin>();
                if (coin != null)
                {
                    // Если компонент Coin найден, увеличиваем счётчик монет
                    totalCoinCount++;
                }
            }
        }

        return totalCoinCount;
    }


    #endregion
}

