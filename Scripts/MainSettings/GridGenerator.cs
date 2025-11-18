using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using static HexCell;
//using static UnityEditor.Experimental.GraphView.GraphView;

// Основной скрипт для генерации сетки
// Создает гексагональную сетку с морским бортом
// Управляет размещением клеток, монет и базовых механик
// Содержит логику для перемещения юнитов
public class GridGenerator : MonoBehaviour
{
    public static GridGenerator GridInstance { get; private set; } // Паттерн Singleton - обеспечивает глобальный доступ к объекту сетки, упрощая взаимодействие между компонентами игры.

    [Header("Конфигурация сетки")]
    [SerializeField] private GridConfig gridConfig; // Объект "gridConfig", автоматически ссылается на данные от класса
                                                    // семененм которого он является.  
                                                    // Из него всё и вытаскиваем.

    // Получение данных из конфигов
    public int gridWidth => gridConfig.gridWidth;
    public int gridHeight => gridConfig.gridHeight;
    public int seaBorder => gridConfig.seaBorder;
    private float spacing => gridConfig.spacing; 
    private float hexWidth => gridConfig.hexWidth; // Ширина клетки (по оси X)
    private float hexHeight => gridConfig.hexHeight; // Высота клетки (по оси Z)
    public GameObject hexPrefab => gridConfig.hexPrefab;
    public GameObject seaPrefab => gridConfig.seaPrefab;

    // Матрицы и списки
    internal HexCell[,] allCells; // Массив для всех клеток
    internal HexCell[,] gridCells; // 2D массив всех клеток

    // 5. Игровые компоненты
    [SerializeField] private CoinSpawner coinSpawner; // Тут храниться логика создания монет и постановки их на учёт
    [SerializeField] private UnitSpawner unitSpawner; // Объект с игроками

    private void Awake()
    {
        /// Активация порождающего паттерна, который, при запуске игры делает так:
        /// Первый объект с этим кодом становится “главным мозгом” управления игровым полем (в нашем случае, первый и единственный объект - GridManager). 
        /// Все последующие попытки создать такого же “мозга” будут автоматически отменяться
        if (GridInstance == null) GridInstance = this; // DontDestroyOnLoad(gameObject); // Сохранит объект между сценами
        else Destroy(gameObject);
    }

    #region Инициализация
    void Start()
    {
        InitializePrefabs();
        InitializeGrid();
        InitializeUnits();
    }

    private void InitializePrefabs()
    {
        if (hexPrefab == null)
        {
            Debug.LogError("Не назначен префаб клетки!");
            return;
        }
    }

    private void InitializeGrid()
    {
        allCells = new HexCell[gridWidth + 2 * seaBorder, gridHeight + 2 * seaBorder];
        GenerateSea();
        gridCells = GenerateGrid();
        //SpawnCoin();

        coinSpawner.SpawnCoin(allCells);
    }

    private void InitializeUnits()
    {
        if (unitSpawner != null)
        {
            unitSpawner.Initialize(allCells);
            unitSpawner.SpawnPlayerShips();
        }
    }

    void Update() // Выделение не снимается если клик происходит по любому из объектов, кроме целевого.
                  // Сейчас выделение снимается корректно, только если клик был вообще мимо всех объектов
                  // т.е. по тому участку сцены, где вообще нет объектов (пустота)
                  // наверное это как-то связано с тем, что любой из объектов (допустим клетка) имеет коллайдер и соответственно
                  // это нажатие (по коллайдеру) некоректно обрабатывается этим "Update"
    {
        try
        {
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                // Проверяем, есть ли выделенный юнит
                if (UnitMovementController.Instance?.IsUnitSelected == true)
                {
                    // 3. Проверяем, клик по объекту с IPointerDownHandler?
                    if (IsPointerOverInteractiveObject())
                    {
                        return; // Клик по юниту/подсветке — не снимаем выделение
                    }

                    // Клик по "мусору" — снимаем выделение
                    UnitMovementController.Instance?.DeselectUnit();
                    DeployButtonManager.ButtonController?.UpdateButtonForShip(null);
                }

            }
        }
        catch { Debug.Log("Ошибка в проверке нажатия (GridGeneration)"); }
    }

    #endregion

    #region Генерация поля

    // Основной метод генерации игрового поля
    private HexCell[,] GenerateGrid()
    {
        //float horizontalStep = hexWidth * Mathf.Sqrt(3) / 2 + spacing;
        //float verticalStep = hexHeight * 0.75f;

        //// Расчет общего центра
        //float totalWidth = (gridWidth + 2 * seaBorder - 1) * horizontalStep;
        //float totalHeight = (gridHeight + 2 * seaBorder - 1) * verticalStep;

        //// Центрируем относительно морского бордера
        //Vector3 centerOffset = new Vector3(
        //    totalWidth / 2 - seaBorder * horizontalStep,
        //    0,
        //    totalHeight / 2 - seaBorder * verticalStep
        //);

        for (int row = 0; row < gridHeight; row++)
        {
            for (int col = 0; col < gridWidth; col++)
            {
                int globalX = col + seaBorder;
                int globalY = row + seaBorder;

                // Проверка границ
                if (globalX >= allCells.GetLength(0) || globalY >= allCells.GetLength(1))
                {
                    Debug.LogError($"Ошибка индекса: {globalX},{globalY}");
                    continue;
                }


                //// Расчет позиции с учетом центрирования
                //float xPos = (col * horizontalStep);
                //float zPos = (row * verticalStep);

                //// Смещение для четных рядов
                //if (row % 2 == 1)
                //    xPos += horizontalStep * 0.5f;

                //// Применяем смещение морского бордера
                //xPos += seaBorder * horizontalStep;
                //zPos += seaBorder * verticalStep;

                Vector3 position = CalculateCellPosition(globalX, globalY, false);

                // Создание клетки
                GameObject hex = Instantiate(hexPrefab, transform);
                hex.transform.localPosition = position;

                HexCell cell = hex.GetComponent<HexCell>();
                if (cell == null)
                {
                    Debug.LogError("Отсутствует компонент HexCell!");
                    continue;
                }

                cell.GridPosition = new Vector2Int(globalX, globalY);
                hex.name = $"Cell_{globalX}_{globalY}";
                allCells[globalX, globalY] = cell;

                // Явно устанавливаем тип клетки
                cell._cellType = CellType.Land;
            }
        }

        return allCells;
    }

    // Общий метод расчёта позиции
    private Vector3 CalculateCellPosition(int x, int y, bool isSea)
    {
        float horizontalStep = hexWidth * Mathf.Sqrt(3) / 2; // + spacing
        float verticalStep = hexHeight * 0.75f; // + spacing

        // Расчет центра
        Vector3 center = new Vector3(
            (allCells.GetLength(0) - 1) * horizontalStep / 2,
            0,
            (allCells.GetLength(1) - 1) * verticalStep / 2
        );

        float xPos = x * horizontalStep;
        float zPos = y * verticalStep;

        if (y % 2 == 1)
            xPos += horizontalStep * 0.5f;

        return new Vector3(xPos - center.x, 0, zPos - center.z);
    }

    // Генерация морских клеток
    void GenerateSea()
    {
        // Генерация по всем возможным координатам
        for (int x = 0; x < allCells.GetLength(0); x++)
        {
            for (int y = 0; y < allCells.GetLength(1); y++)
            {
                // Проверка на принадлежность к морю
                bool isSea = x < seaBorder ||
                            x >= seaBorder + gridWidth ||
                            y < seaBorder ||
                            y >= seaBorder + gridHeight;

                if (isSea && allCells[x, y] == null)
                {
                    CreateSeaCell(x, y);
                }
            }
        }
    }

    // Создание морской клетки
    void CreateSeaCell(int x, int y)
    {
        //bool isTop = y < seaBorder;

        //float horizontalStep = hexWidth * Mathf.Sqrt(3) / 2 + spacing;
        //float verticalStep = hexHeight * 0.75f;

        //// Тот же общий центр, что и в GenerateGrid
        //float totalCenterX = (HexGridConfig.totalWidth - 1) / 2f * horizontalStep;
        //float totalCenterZ = (HexGridConfig.totalHeight - 1) / 2f * verticalStep;

        //// Позиция относительно общего центра
        //float xPos = (x * horizontalStep) - totalCenterX;
        //float zPos = (y * verticalStep) - totalCenterZ;

        //// Смещение чётных рядов (как в суше)
        //if (y % 2 == 1)
        //    xPos += horizontalStep * 0.5f;

        Vector3 position = CalculateCellPosition(x, y, true);

        GameObject sea = Instantiate(seaPrefab, transform);
        sea.transform.localPosition = position;
        sea.layer = 6;

        HexCell cell = sea.GetComponent<HexCell>() ?? sea.AddComponent<HexCell>();
        sea.AddComponent<MeshCollider>(); // Добавляем коллайдер для возможности взаимодействия с другими объектами
        sea.GetComponent<MeshCollider>().convex = true;

        cell.GridPosition = new Vector2Int(x, y);
        allCells[x, y] = cell;
        sea.name = $"Sea_{x}_{y}";

        // Явно устанавливаем тип клетки
        cell._cellType = CellType.Sea;

    }

    // Для визуализации в редакторе
    void OnDrawGizmos()
    {
        if (Application.isPlaying) return;

        //CalculateHexSize();
        Gizmos.color = Color.cyan;

        // Рисуем границы будущей сетки
        float totalWidth = (gridWidth - 1) * hexWidth * Mathf.Sqrt(3) / 2;
        float totalHeight = (gridHeight - 1) * hexHeight * 0.75f;
        Gizmos.DrawWireCube(transform.position, new Vector3(totalWidth, 0.1f, totalHeight));
    }

    #endregion

    #region Удобства

    public HexCell GetCell(int x, int y)
    {
        if (x >= 0 && x < allCells.GetLength(0) &&
            y >= 0 && y < allCells.GetLength(1))
        {
            return allCells[x, y];
        }
        return null;
    }

    // Проверяем, есть ли IPointerDownHandler на объекте под кликом
    private bool IsPointerOverInteractiveObject()
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current);

        if (Input.touchCount > 0)
            eventData.position = Input.GetTouch(0).position;
        else
            eventData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            // Проверяем, есть ли IPointerDownHandler на объекте
            if (result.gameObject.GetComponent<IPointerDownHandler>() != null)
            {
                return true;
            }
        }

        return false;
    }
    #endregion
}
