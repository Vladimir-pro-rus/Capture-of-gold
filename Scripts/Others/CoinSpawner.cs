using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HexCell;

public class CoinSpawner : MonoBehaviour
{
    [Header("Зависимости")]
    [SerializeField] private GridConfig gridConfig;

    // Создаёт монеты на случайных клетках земли
    internal void SpawnCoin(HexCell[,] allCells) // , int seaBorder, int gridWidth, int gridHeight
    {
        if (gridConfig.coinPrefab == null)
            return;

        List<HexCell> availableCells = GetRandomLandCell(allCells); // Получение клетки земли 
        if (availableCells == null || availableCells.Count == 0) return;

        foreach (HexCell currentCell in availableCells)
        {
            GameObject coinObj = Instantiate(gridConfig.coinPrefab, currentCell.transform); // Создаём монету
            coinObj.name = "Coin_" + currentCell.name; // Присваиваем ей имя
            coinObj.transform.position = currentCell.transform.position + Vector3.up * 0.5f; // Поднимаем монету над ячейкой

            // Настраиваем общие данные для корректной работы корутины вращения
            Coin coinScript = coinObj.GetComponent<Coin>(); // Обращаемся (получаем) к компоненту объекта монеты

            if (coinScript != null)
            {
                coinScript.SetRotationSpeed(UnityEngine.Random.Range(80f, 120f));
                coinScript.SetFloatHeight(UnityEngine.Random.Range(0.0010f, 0.0015f));
                coinScript.SetFloatSpeed(0.8f);
            }
        }

        // Инициализация счётчика монет
        int totalCoins = FindObjectsOfType<Coin>().Length;
        ScoreManager.Counter.Initialize(totalCoins);
    }

    // Получаем рандомную клетку земли
    private List<HexCell> GetRandomLandCell(HexCell[,] allCells)
    {
        List<HexCell> allLandCells = new List<HexCell>(); // Список для хранения клеток земли

        for (int x = gridConfig.seaBorder; x < gridConfig.gridWidth + gridConfig.seaBorder; x++) // Начинаем с 3; до 8; - условие для просчёта только клеток внутри отбортовки
        {
            for (int y = gridConfig.seaBorder; y < gridConfig.gridHeight + gridConfig.seaBorder; y++) // Начинаем с 3; до 8; - условие для просчёта только клеток внутри отбортовки
            {
                HexCell cell = allCells[x, y];
                if (cell != null && cell.Type == CellType.Land && !cell.HasContent<Coin>())
                {
                    allLandCells.Add(cell); // Формируем список только из клеток земли
                }
            }
        }

        int totalCells = allLandCells.Count;
        int targetCount = Mathf.CeilToInt(totalCells * 0.10f); // % соотношение монет к ячейкам земли

        targetCount = Mathf.Clamp(targetCount, 0, totalCells); // Метод Mathf.Clamp(targetCount, 0, totalCells) ограничивает значение targetCount в заданных пределах.

        // Перемешиваем клетки алгоритмом Фишера-Йетса
        for (int i = 0; i < allLandCells.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, allLandCells.Count);
            HexCell temp = allLandCells[i];
            allLandCells[i] = allLandCells[randomIndex];
            allLandCells[randomIndex] = temp;
        }

        // Возвращаем первые targetCount% из перемешанного списка
        return allLandCells.Take(targetCount).ToList();
    }

}
