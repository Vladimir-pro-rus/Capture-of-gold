using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class UnitController : MonoBehaviour, IPointerDownHandler
{
    [Header("Настройки")]
    public float moveSpeed = 5f; // Скорость перемещения юнитов
    public virtual float heightOffset { get; protected set; } // Смещение для юнитов по оси y
                                                              // свойство set имеет модификатор protected, для того, чтобы это свойство можно было переопределить в наследниках

    [HideInInspector] public Player owner; // Ссылка на владельца через систему Player

    // Для работы с перечислением категорий объекта
    public abstract UnitCategory Category { get; }

    public void Initialize(Player player)
    {
        owner = player; // Инициализация владельца при создании юнита
    }

    public virtual HexCell CurrentCell { get; protected set; } // Текущая ячейка
                                                               // virtual - Помечает метод/свойство как переопределяемое в дочерних классах.

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        // Проверка 1: Есть ли владелец и GameManager
        if (owner == null || GameManager.administrator == null)
        {
            Debug.LogError("Не настроена ссылка на владельца или GameManager!");
            return;
        }

        // Проверка 2: Совпадает ли ID владельца с текущим игроком
        if (!GameManager.administrator.CanSelectUnit(owner.playerID))
        {
            Debug.Log($"Сейчас ход игрока {GameManager.administrator.CurrentPlayer}. Вы не можете управлять этим юнитом.");
            return;
        }

        // Поиск GridGenerator с проверкой
        GridGenerator grid = FindObjectOfType<GridGenerator>();
        if (grid == null || CurrentCell == null)
        {
            Debug.LogError($"Ошибка выбора юнита {name}: {(grid == null ? "GridGenerator не найден" : "Клетка не назначена")}");
            return;
        }

        UnitMovementController.Instance.SelectUnit(this); // Передаём управление в UnitMovementController

        //grid.SelectUnit(this); 
    }

    // Метод для перемещения
    // Для пирата вынесен отельно в наследуемый класс. Корабль же перемещается по методу отсюда
    // В дальнейшем для перемещения других типов юнитов, MoveTo должен быть тут общим а в каждом классе свой (как с пиратами)
    public virtual void MoveTo(HexCell targetCell)
    {
        if (!CanMoveTo(targetCell))
        {
            Debug.Log("Общие условия перемещения не выполнены");
            return;
        }

        // Реализация перемещения по умолчанию
        StartCoroutine(SmoothMove(targetCell));
        UpdateCellOccupation(targetCell);
    }

    // Обновляет состояние клетки в которую перемещается объект
    private void UpdateCellOccupation(HexCell targetCell)
    {
        if (targetCell == null)
        {
            Debug.LogWarning("Попытка перемещения в null-клетку");
            return;
        }

        // 1. Пытаемся занять новую клетку
        bool success = targetCell.TrySetContent(this);

        if (!success)
        {
            Debug.LogError($"Не удалось переместиться в клетку {targetCell.GridPosition}");
            return;
        }

        // 2. Освобождаем старую клетку
        if (CurrentCell != null)
        {
            CurrentCell.ClearContent(GetType());
        }

        // 3. Обновляем ссылку
        CurrentCell = targetCell;
    }

    // Совокупность проверок перед перемещением для переданной клетки
    internal virtual bool CanMoveTo(HexCell targetCell)
    {
        // Базовые проверки для всех юнитов
        return targetCell != null
        && !targetCell.HasContent<PirateController>()
        && CheckMovementRules(targetCell);
    }

    // Общая проверка о возможности перемещения объекта в эту клетку "targetCell"
    protected virtual bool CheckMovementRules(HexCell targetCell)
    {
        // Тут можно прописать общие правила для всех юнитов
        return true;
    }

    // Базовый метод для смены ссылок на клетку в которой распологается объект
    // Так же, запускает очистку старой клетки от контента юнита
    public void SetCurrentCell(HexCell newCell)
    {
        if (newCell == null || newCell == CurrentCell)
        {
            Debug.Log("Новая клетка не существует, или равна стартовой");
            return;
        }

        // Освобождаем старую клетку ПОСЛЕ успешного захвата новой
        if (CurrentCell != null)
        {
            CurrentCell.ClearContent(GetType());
        }

        // Обновляем ссылку
        CurrentCell = newCell;
    }

    // Метод нужен для корректного расчёта координат и соотв. размещения фишки игрока при перемещении
    internal IEnumerator SmoothMove(HexCell targetCell)
    {
        Vector3 targetPos = CalculateTargetPosition(targetCell);
        float progress = 0;

        while (progress < 1f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPos, progress); // Определение точек между которыми будет перемещаться объект
            progress += Time.deltaTime * moveSpeed;
            yield return null;
        }

        transform.position = targetPos;
    }

    // Возвращает координаты передаваемой клетки
    protected Vector3 CalculateTargetPosition(HexCell targetCell)
    {
        // Получаем базовую позицию клетки
        Vector3 cellPosition = targetCell.transform.position;

        // Добавляем смещение для пирата (высота + 0.3f)
        return new Vector3(
        cellPosition.x,
        cellPosition.y + heightOffset, // Используем Y-координату клетки
        cellPosition.z
        );
    }

}

// Помогает разделить юниты на зоны их возможного расположения
public enum UnitCategory
{
    Naval, // Корабли (только море)
    Ground // Пираты (только суша)
}