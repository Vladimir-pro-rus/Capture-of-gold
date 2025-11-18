using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static HexCell;

// Собирает в себе логику по выбору и перемещению юнитов
public class UnitMovementController : MonoBehaviour
{
    public static UnitMovementController Instance { get; private set; }

    [Header("Зависимости")]
    [SerializeField] private GridConfig gridConfig;
    //[SerializeField] HighlightController highlightController;

    private UnitController selectedUnit;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Выбор юнита
    public void SelectUnit(UnitController unit)
    {
        // Всегда очищаем предыдущие подсветки
        HighlightController.Highlight.ClearHighlights();

        // Обновляем текущую клетку юнита каждый раз, как происходит новый выбор юнита
        unit.SetCurrentCell(unit.CurrentCell);

        // Устанавливаем выбранный юнит
        selectedUnit = unit;

        // Показываем зону перемещения
        ShowMovementRange(unit.CurrentCell); // Передаём клетку на которой стоит юнит

        Debug.Log($"Выбран юнит на клетке {unit.CurrentCell.GridPosition}");
    }

    // Попытка передвижения
    public void TryMoveUnit(HexCell targetCell)
    {
        if (selectedUnit == null || GameManager.administrator.Moves <= 0) return;

        // Проверяем возможность хода в зависимости от типа юнита
        if (selectedUnit is PirateController)
        {
            // Для пиратов проверяем тип клетки и занятость
            if (targetCell.Type != HexCell.CellType.Land ||
                targetCell.GetContent<PirateController>() != null)
            {
                Debug.Log("Неверный ход для пирата!");
                return;
            }
        }
        else if (selectedUnit is ShipController)
        {
            // Для кораблей проверяем тип клетки и занятость
            if (targetCell.Type != HexCell.CellType.Sea ||
                targetCell.GetContent<ShipController>() != null)
            {
                Debug.Log("Неверный ход для корабля!");
                return;
            }
        }

        selectedUnit.MoveTo(targetCell); // MoveTo вызывается от выбранного юнита, соответственно сначала идёт поиск метода в наследнике (который непосредственное висит на объекте), а затем если метода нет,то поиск метода происходит в базовом классе
        GameManager.administrator.UseMove();
        HighlightController.Highlight.ClearHighlights();

        // Обновляем кнопку высадки (если это корабль)
        if (selectedUnit is ShipController shipCtrl) // Если выбранный юнит содержит "ShipController", значит это корабль.
                                                     // Получаем этот компонент и передаём информацию в скрипт кнопки для её обновления
        {
            DeployButtonManager.ButtonController?.UpdateButtonForShip(shipCtrl);
        }

        selectedUnit = null;
    }

    // Создаёт подсветки с возможными перемещениями
    public void ShowMovementRange(HexCell center)
    {
        var cells = GetCellsInRadius(center, gridConfig.moveRadius); // Передаём в GetCellsInRadius центр клетки на которой стоит юнит + радиус поиска возможных ходов
                                                                     // Результат, который получаем в cells - список клеток в радиусе
                                                                     // Получаем выбранного юнита
        foreach (var cell in cells)
        {
            if (selectedUnit is PirateController)
            {
                if (cell.Type == CellType.Land && cell.GetContent<UnitController>() == null)
                {
                    HighlightController.Highlight.CreateHighlight(cell);
                }
            }
            else if (selectedUnit is ShipController)
            {
                if (cell.Type == CellType.Sea && cell.GetContent<UnitController>() == null)
                {
                    HighlightController.Highlight.CreateHighlight(cell);
                }
            }
        }
    }

    // Получение клеток в радиусе
    public List<HexCell> GetCellsInRadius(HexCell center, float radius)
    {
        List<HexCell> result = new List<HexCell>(); // Будущий список для хранения перечня найденных ячеек

        int layerMask = LayerMask.GetMask("Cell"); // Вводим ограничение для поиска сферы - только для Tag = Cell
        // Создаем невидимую сферу вокруг центральной клетки и ищем все объекты, которые в неё попадают
        Collider[] hitColliders = Physics.OverlapSphere(center.transform.position, radius * 1.2f, layerMask);

        // Перебираем все найденные объекты
        foreach (var hit in hitColliders)
        {
            HexCell cell = hit.GetComponent<HexCell>(); // Получаем данные о каждой найденной клетке из foreach
            // Это клетка?      // Это центральная клетка? (от которой берётся отсчёт возможных ходов)
            if (cell != null && cell != center)
            {
                result.Add(cell);
            }
        }
        return result;
    }

    public void DeselectUnit()
    {
        HighlightController.Highlight.ClearHighlights(); // Очищаем подсветки возможности хода
        LandingHighlighter.Backlight.Clear(); // Очищаем подсветки возможности высадки
        selectedUnit = null;
        Debug.Log("Сброс выделения");
    }


    // Для совместимости с текущей логикой GridGenerator.Update()
    public bool IsUnitSelected => selectedUnit != null;
    public bool IsValidClickTarget(GameObject target)
    {
        return target.CompareTag("Highlight") ||
               (target.GetComponent<UnitController>() != null &&
                target.GetComponent<UnitController>().owner.playerID == GameManager.administrator.CurrentPlayer);
    }
}
