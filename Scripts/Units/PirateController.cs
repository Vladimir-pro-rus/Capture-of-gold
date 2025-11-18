using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateController : UnitController
{
    public override UnitCategory Category => UnitCategory.Ground; // Присваиваем юнитам в этом классе категорию "земля"
    public override float heightOffset => 0.3f; // Смещение пирта по оси у. Переопределяется тут, т.к. это класс, который висит непосредственно на пирате


    // Переопределённый метод перемещения для пиратов
    public override void MoveTo(HexCell targetCell)
    {
        if (targetCell == null) return;

        if (!CanMoveTo(targetCell))
        {
            Debug.Log("Невозможно переместиться: условия не выполнены");
            return;
        }

        // Сохраняем текущую позицию
        Vector3 startPos = transform.position;

        // Освобождаем текущую клетку ПЕРЕД перемещением
        HexCell previousCell = CurrentCell;
        if (previousCell != null)
        {
            previousCell.ClearContent(GetType());
        }

        // Пытаемся занять новую клетку
        if (targetCell.TrySetContent(this))
        {
            CurrentCell = targetCell;

            // Запускаем анимацию перемещения
            StartCoroutine(SmoothMove(targetCell));
        }
        // Восстановление позиции при ошибке
        else if (previousCell != null)
        {
            previousCell.TrySetContent(this);
            CurrentCell = previousCell;
            transform.position = startPos;
        }
    }

    // Проверяет условия возможности размещения объекта на выбранной клетке
    protected override bool CheckMovementRules(HexCell targetCell)
    {
        // Специфичные проверки для пиратов
        if (targetCell.Type != HexCell.CellType.Land)
        {
            Debug.Log("Пираты могут перемещаться только по суше!");
            return false;
        }

        return base.CheckMovementRules(targetCell);
    }
}

