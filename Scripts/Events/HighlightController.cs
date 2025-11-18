using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HighlightController : MonoBehaviour
{
    public static HighlightController Highlight;

    public HexCell cell; // Ссылка на связанную клетку
    [SerializeField] private GameObject highlightPrefab;
    private List<GameObject> activeHighlights = new List<GameObject>(); // Список созданных подсветок, для удобного взаимодействия со всей группой
    private System.Action<HexCell> selectionCallback;


    private void Awake() => Highlight = this;
    
    // Создание подсветки 
    internal GameObject CreateHighlight(HexCell cell)
    {
        GameObject highlight = Instantiate(
            highlightPrefab,
            cell.transform.position + Vector3.up * 0.12f,
            Quaternion.Euler(-90f, 0f, 0f)
        );

        highlight.transform.SetParent(cell.transform); // Устанавливаем родителя для определения создваемой подсветки, как дочернего элемента "cell"

        highlight.tag = "Highlight";

        // Добавляем компонент для обработки клика
        SeaSpot spot = highlight.AddComponent<SeaSpot>();
        spot.Initialize(cell);

        activeHighlights.Add(highlight); // Объеденяет подсветки в единый список для дальнейшего удобного взаимодействия

        return highlight;

    }

    // Очистка всех подсветок
    internal void ClearHighlights()
    {
        foreach (var highlight in activeHighlights)
        {
            Destroy(highlight);
        }
        activeHighlights.Clear();


    }

    // Вложенный класс для обработки кликов
    private class SeaSpot : MonoBehaviour, IPointerDownHandler
    {
        internal HexCell linkedCell;

        public void Initialize(HexCell cell) => linkedCell = cell;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (linkedCell == null)
            {
                Debug.LogError("Клетка (Cell) не назначена!", this);
                return;
            }

            if (GridGenerator.GridInstance == null) // Проверка существования сетки
            {
                Debug.LogError("Сетка в GridGenerator отсутствует!");
                return;
            }

            Debug.Log($"Передаём клетку: {linkedCell.GridPosition}");
            UnitMovementController.Instance.TryMoveUnit(linkedCell); // Вызов функции перемещения
        }    
    }
}

