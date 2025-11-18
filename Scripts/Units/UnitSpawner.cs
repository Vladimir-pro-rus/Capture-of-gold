using System.Collections.Generic;
using UnityEngine;
using static HexCell;
using static UnityEngine.UI.GridLayoutGroup;


// UnitSpawner - отвечает за спавн кораблей игроков
public class UnitSpawner : MonoBehaviour
{
    [Header("Игроки")]
    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    [Header("Корабли игроков")]
    [SerializeField] public GameObject playerShipPrefab; // Общий префаб корабля

    [Header("Конфигурация")]
    [SerializeField] private HexGridConfig gridConfig;

    private HexCell[,] _gridCells;
   
    // Инициализирует префаб корабля, для дальнейшего использования
    public static UnitSpawner ShipPrefabInitialize { get; private set; }

    void Awake()
    {
        if (ShipPrefabInitialize == null)
        {
            ShipPrefabInitialize = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Убедимся, что gridCells получены
        if (_gridCells == null)
        {
            Debug.LogError("GridCells не инициализированы! Вызовите Initialize()");
            return;
        }
    }

    public void Initialize(HexCell[,] gridCells)
    {
        _gridCells = gridCells;
    }

    public void SpawnPlayerShips()
    {
        Vector2Int[] shipPositions = FindOppositeSeaPositions(); // Объект "GridInstance", обесечивает доступ к объекту в целом, позволяет обращаться к "любому" методу внутри него.

        if (shipPositions == null || shipPositions.Length != 2)
        {
            Debug.LogError("Не удалось найти подходящие позиции для кораблей!");
            return;
        }

        // Проверяем клетки перед спавном
        HexCell cell1 = GridGenerator.GridInstance.GetCell(shipPositions[0].x, shipPositions[0].y);
        HexCell cell2 = GridGenerator.GridInstance.GetCell(shipPositions[1].x, shipPositions[1].y);

        if (cell1 != null && cell2 != null &&
            cell1.Type == HexCell.CellType.Sea &&
            cell2.Type == HexCell.CellType.Sea)
        {
            // Очищаем клетки от существующего контента
            cell1.ClearAllContent();
            cell2.ClearAllContent();

            SpawnShip(player1, shipPositions[0]);
            SpawnShip(player2, shipPositions[1]);
        }
        else
        {
            Debug.LogError("Найденные позиции не являются морскими клетками!");
        }
    }

    // Возвращает противоположные клетки моря для размещения кораблей
    public Vector2Int[] FindOppositeSeaPositions()
    {
        List<Vector2Int> seaCells = new List<Vector2Int>();

        // Проверяем ВСЕ клетки в массиве
        for (int x = 0; x < GridGenerator.GridInstance.allCells.GetLength(0); x++)
        {
            for (int y = 0; y < GridGenerator.GridInstance.allCells.GetLength(1); y++)
            {
                // Проверяем существование клетки и её тип
                if (GridGenerator.GridInstance.allCells[x, y] != null && GridGenerator.GridInstance.allCells[x, y].Type == HexCell.CellType.Sea)
                {
                    seaCells.Add(new Vector2Int(x, y));
                    //Debug.Log($"Найдена морская клетка: ({x},{y})");
                }
            }
        }

        // Если не нашли ни одной морской клетки
        if (seaCells.Count == 0)
        {
            Debug.LogError("На поле нет морских клеток!");
            return null;
        }

        // Поиск противоположных позиций
        for (int i = 0; i < seaCells.Count; i++)
        {
            int oppositeX = GridGenerator.GridInstance.gridWidth + GridGenerator.GridInstance.seaBorder * 2 - 1 - seaCells[i].x;
            int oppositeY = GridGenerator.GridInstance.gridHeight + GridGenerator.GridInstance.seaBorder * 2 - 1 - seaCells[i].y;

            // Проверяем границы
            if (oppositeX >= 0 && oppositeX < GridGenerator.GridInstance.allCells.GetLength(0) &&
                oppositeY >= 0 && oppositeY < GridGenerator.GridInstance.allCells.GetLength(1))
            {
                // Проверяем тип противоположной клетки
                if (GridGenerator.GridInstance.allCells[oppositeX, oppositeY] != null &&
                    GridGenerator.GridInstance.allCells[oppositeX, oppositeY].Type == HexCell.CellType.Sea)
                {
                    //Debug.Log($"Найдены противоположные позиции: {seaCells[i]} и ({oppositeX},{oppositeY})");
                    return new Vector2Int[] {
                    seaCells[i],
                    new Vector2Int(oppositeX, oppositeY)
                };
                }
            }
        }

        Debug.LogError("Не удалось найти противоположные морские клетки!");
        return null;
    }


    public void SpawnShip(Player player, Vector2Int position)
    {
        HexCell cell = GridGenerator.GridInstance.GetCell(position.x, position.y);

        if (cell == null)
        {
            Debug.LogError($"Ячейка не найдена в позиции {position}");
            return;
        }

        GameObject shipInstance = Instantiate(playerShipPrefab);

        // Получаем контроллер цвета парусов 
        SailColorSystem sailSystem = shipInstance.GetComponentInChildren<SailColorSystem>(true);
        ShipController controller = shipInstance.GetComponent<ShipController>();
        UnitController unitController = shipInstance.GetComponent<UnitController>(); // Это нужно обыграть. Получение этого скрипта для корабля - лишние затраты памяти

        // Проверка критически важных компонентов
        if (sailSystem == null)
        {
            Debug.LogError("SailColorSystem не найден на корабле! Префаб настроен неправильно.", shipInstance);
            Destroy(shipInstance);
            return;
        }

        try
        {
            // Инициализация цвета парусов
            int sailColorIndex = player.SelectedSailColorIndex;
            sailSystem.ApplyColorToAllSails(sailColorIndex);

            // Размещение на карте
            if (!cell.TrySetContent(controller))
            {
                Debug.LogError($"Ошибка размещения в {position}");
                Destroy(shipInstance);
                return;
            }

            // Инициализация контроллеров
            controller.InitializeShip(player, cell);
            unitController.Initialize(player);
            player.RegisterShip(controller);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Фатальная ошибка инициализации: {e.Message}\n{e.StackTrace}");
            Destroy(shipInstance);
            throw; // Пробрасываем исключение дальше для отладки
        }
    }
}
