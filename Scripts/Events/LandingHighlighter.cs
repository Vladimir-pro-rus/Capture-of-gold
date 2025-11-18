using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LandingHighlighter : MonoBehaviour
{
    public static LandingHighlighter Backlight; 

    [Header("Основные настройки")]
    [SerializeField] private GameObject highlightPrefab; // Префаб подсветки
    [SerializeField] private Color landingColor = new Color(0.8f, 0.8f, 0.8f, 0.4f); // Серый с прозрачностью
    [SerializeField] private float radius = 0.6f; // Радиус поиска клеток
    [SerializeField] private string cellTag = "Cell"; // Тег для поиска клеток

    private List<GameObject> activeHighlights = new List<GameObject>();

    private System.Action<HexCell> selectionCallback;
    private bool isActive; // Флаг говорящие об активации подсветки

    private void Awake() => Backlight = this;

    private void Update()
    {
        if (!isActive) return;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position); 
            bool isValidClick = false;

            if (Physics.Raycast(ray, out var hit))
            {
                isValidClick = hit.collider.GetComponent<LandingSpot>() != null;
            }

            if (!isValidClick && !EventSystem.current.IsPointerOverGameObject())
            {
                Clear();
                Debug.Log("Сброс высадки из-за невалидного клика");
            }
        }
    }

    // Показывает подсветку для корабля
    public void ShowForShip(ShipController ship, System.Action<HexCell> callback)
    {
        Clear();
        isActive = true; 
        selectionCallback = callback;

        var shipPosition = ship.CurrentCell.transform.position;
        var nearbyCells = Physics.OverlapSphere(shipPosition, radius); // Создаёт сферу, находит и возвращает все объекты имеющие Collider в радиусе этой сферы

        foreach (var collider in nearbyCells) // Перебираем каждую полученную клетку с коллайдером
        {
            ProcessCellCandidate(collider);
        }
    }

    // Создаёт подсветку для каждой переданной клетки имеющей HexCell
    private void ProcessCellCandidate(Collider collider)
    {
        if (collider != null && !collider.CompareTag(cellTag)) return;

        HexCell cell = collider.GetComponent<HexCell>();
        if (cell != null && cell.Type == HexCell.CellType.Land && !cell.GetComponent<UnitController>())
        {
            CreateHighlight(cell);
        }
        else
            Debug.Log("Предполагаемая клетка для высадки не соответствует условиям");
    }

    // Создание подсветки на клетке
    private GameObject CreateHighlight(HexCell cell)
    {
        // Создаём подсветку как дочерний объект клетки
        GameObject highlight = Instantiate(
            highlightPrefab,
            cell.transform.position + Vector3.up * 0.12f, // Позиция над клеткой
            Quaternion.identity, // Нулевой поворот
            cell.transform // Родитель
        );

        // Сбрасываем локальные трансформации
        highlight.transform.localScale = Vector3.one * 0.9f; // Масштаб 90% от родителя
        highlight.transform.localRotation = Quaternion.identity;

        // Настройка визуала
        highlight.GetComponent<Renderer>().material.color = landingColor;

        // Добавляем компонент для обработки клика
        LandingSpot spot = highlight.AddComponent<LandingSpot>();
        spot.Initialize(cell);

        activeHighlights.Add(highlight); // Объеденяет подсветки в единый список для дальнейшего удобного взаимодействия

        return highlight;
    }

    // Удаляет все подстветки из списка подстветок
    public void Clear()
    {
        isActive = false;
        foreach (var h in activeHighlights) Destroy(h);
        activeHighlights.Clear();
    }

    // Получает все подсветки 
    public List<HexCell> GetAvailableCells()
    {
        List<HexCell> availableCells = new List<HexCell>();

        foreach (GameObject highlight in activeHighlights)
        {
            // Получаем компонент LandingSpot, который содержит ссылку на соответствующую клетку
            LandingSpot spot = highlight.GetComponent<LandingSpot>();
            if (spot != null && spot.linkedCell != null)
            {
                availableCells.Add(spot.linkedCell);
            }
        }

        return availableCells;
    }


    // Вложенный класс для обработки выбора
    private class LandingSpot : MonoBehaviour, IPointerDownHandler
    {
        internal HexCell linkedCell;

        public void Initialize(HexCell cell) => linkedCell = cell;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (linkedCell != null && Backlight != null)
            {
                Backlight.selectionCallback?.Invoke(linkedCell);
                Backlight.Clear();
            }
        }
    }
}
