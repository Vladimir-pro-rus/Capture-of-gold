using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static HexCell;

// ShipController - скрипт самого корабля
//[RequireComponent(typeof(UnitController))]
public class ShipController : UnitController, IPointerDownHandler
{
    public override UnitCategory Category => UnitCategory.Naval;

    [Header("Префабы пиратов")]
    [SerializeField] private GameObject piratePrefabPlayer1; // Префаб для игрока 1
    [SerializeField] private GameObject piratePrefabPlayer2; // Префаб для игрока 2
    [SerializeField] public int availablePirates = 3; // Колличество доступных пиратов для высадки

    // Переменная возвращающая результат, может ли пират быть высажен
    public bool CanDeploy =>
    availablePirates > 0
    && CheckLandNearby(CurrentCell, 0.6f)
    && isSelected
    && GameManager.administrator.CanSelectUnit(owner.playerID);

    private bool isSelected = false; // Флаг выделения объекта

    [Header("Текущее положение")]
    // override - Позволяет заменить реализацию виртуального метода в дочернем классе.
    // Тут, если без "override", то мы будем обращаться к базовому классу "UnitController",
    // а если с "override", то мы работаем с переопределённым методом внутри "ShipController", не взаимодействуя напрямую с "UnitController"
    [SerializeField] private HexCell currentCell; // Приватное поле для хранения значения
    
    // Переопределяем метод выбора юнита
    public override void OnPointerDown(PointerEventData eventData)
    {
        //Debug.Log("Ship clicked!");
        base.OnPointerDown(eventData);

        // Проверяем права игрока перед выбором
        if (!GameManager.administrator.CanSelectUnit(owner.playerID))
        {
            return;
        }

        isSelected = true;
        UpdateDeploymentStatus();
    }

    // Текущая ячейка
    public override HexCell CurrentCell // Переопределение свойства базового класса через virtual / override
    {
        get => currentCell;
        protected set => currentCell = value;
    }

    // Инициализация корабля
    public void InitializeShip(Player player, HexCell startCell)
    {
        owner = player; // Устанавливаем владельца

        // Проверка клетки перед размещением
        if (startCell == null)
        {
            Debug.LogError("Клетка не существует!");
            Destroy(gameObject);
            return;
        }

        transform.position = startCell.transform.position;
        currentCell = startCell;
    }

    //// Снятие выделения
    //private void OnDeselect()
    //{
    //    if (!isSelected) return; // Защита от повторного вызова

    //    isSelected = false;
    //    HighlightController.Highlight.ClearHighlights();
    //    UpdateDeploymentStatus();
    //}

    // Проверка для корабля на предмет того подходит ли клетка для него
    protected override bool CheckMovementRules(HexCell targetCell)
    {
        // Специфичные проверки для кораблей
        if (targetCell.Type != HexCell.CellType.Sea)
        {
            Debug.Log("Корабли могут перемещаться только по морю!");
            return false;
        }

        return base.CheckMovementRules(targetCell);
    }

    #region Высадка пирата

    // Метод для проверки возможности высадки
    internal bool CheckLandNearby(HexCell center, float radius)
    {
        // Получаем все клетки в радиусе
        Collider[] hitColliders = Physics.OverlapSphere(center.transform.position, radius);

        // Проверяем каждую найденную клетку
        foreach (var hit in hitColliders)
        {
            HexCell cell = hit.GetComponent<HexCell>();
            if (cell != null)
            {
                // Проверяем, является ли клетка сушей и не занята ли пиратом
                if (cell.Type == HexCell.CellType.Land && cell.GetContent<PirateController>() == null)
                {
                    return true; // Нашли свободную сушу
                }
            }
        }

        return false; // Подходящая клетка не найдена
    }

    // Обновляем статус возможности высадки
    private void UpdateDeploymentStatus()
    {
        DeployButtonManager.ButtonController?.UpdateButtonForShip(isSelected ? this : null);
    }

    // Подготовка к высадке пирата
    public void DeployPirate(bool isAI = false)
    {
        if (!CanDeploy)
        {
            Debug.Log("Невозможно высадить пирата: условия не выполнены");
            return;
        }

        LandingHighlighter.Backlight.ShowForShip(this, HandleLandingSelection);

        if (isAI)
        {
            // Получаем список подсвеченных клеток
            List<HexCell> availableCells = LandingHighlighter.Backlight.GetAvailableCells();

            if (availableCells.Count > 0)
            {
                // Выбираем случайную или первую клетку
                HexCell selectedCell = availableCells[UnityEngine.Random.Range(0, availableCells.Count)];
                HandleLandingSelection(selectedCell);
            }
            else
            {
                Debug.Log("Нет доступных клеток для высадки");
            }
        }
        else
        {
            Debug.Log("Выберите клетку для высадки");
        }
    }

    // Высадка пирата
    private void HandleLandingSelection(HexCell selectedCell)
    {
        if (selectedCell == null || selectedCell.Type != HexCell.CellType.Land)
        {
            Debug.LogError("Некорректная клетка для высадки!");
            return;
        }

        // Создаем пирата с правильными трансформами
        GameObject pirateGo = Instantiate(
        GetPiratePrefab(),
        selectedCell.transform.position + Vector3.up * 0.35f,
        Quaternion.identity,
        selectedCell.transform // Родитель
        );

        // Проверяем, что объект создан
        if (pirateGo == null)
        {
            Debug.LogError("Не удалось создать пирата!");
            return;
        }

        // Получаем компонент контроллера
        PirateController pirateController = pirateGo.GetComponent<PirateController>();
        if (pirateController == null)
        {
            Debug.LogError("Не найден компонент PirateController!");
            Destroy(pirateGo);
            return;
        }

        // Инициализация пирата
        pirateController.Initialize(owner);

        // Настройка позиции
        pirateGo.transform.localRotation = Quaternion.identity;
        pirateGo.transform.localScale = Vector3.one * 0.26f;

        // Попытка разместить в клетке
        if (!selectedCell.TrySetContent(pirateController))
        {
            Debug.LogError("Не удалось разместить пирата на клетке!");
            Destroy(pirateGo);
            return;
        }

        // Обновляем состояние
        pirateController.SetCurrentCell(selectedCell);
        availablePirates--;
        GameManager.administrator.UseMove(); // Запускаем метод, уменьшающий колличество возможных ходов игрока после высадки пирата

        UpdateDeploymentStatus();

        if (availablePirates <= 0)
            DeployButtonManager.ButtonController.UpdateButtonForShip(null);
    }

    // Возвращает префаб первого или второго пирата, в зависимости от того, какой игрок его запрашивает
    private GameObject GetPiratePrefab()
    {
        return owner.playerID == 1 ? piratePrefabPlayer1 : piratePrefabPlayer2;
    }

    #endregion
}