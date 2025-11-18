// GridConfig.cs
using UnityEngine;

[CreateAssetMenu(fileName = "GridConfig", menuName = "GameSettings/GridConfig", order = 1)] 
public class GridConfig : ScriptableObject
{
    [Header("Размеры сетки")]
    public int gridWidth = 8; 
    public int gridHeight = 8;
    public int seaBorder = 3; // Водный барьер

    [Header("Префабы")]
    public GameObject hexPrefab;
    public GameObject seaPrefab;
    public GameObject coinPrefab;

    [Header("Настройки перемещения")]
    public float moveRadius = 0.5f; // Для поиска вокруг себя

    [Header("Параметры монет")]
    public float coinSpawnPercentage = 0.1f; // 10% от клеток поля
    public Vector2 coinRotationSpeedRange = new Vector2(80f, 120f);
    public Vector2 coinFloatHeightRange = new Vector2(0.0010f, 0.0015f); // Реализует плавающий эфект на клетке
    public float coinFloatSpeed = 0.8f; // Скорость полёта

    [Header("Геометрия гекса")]
    public float hexWidth = 1f;
    public float hexHeight = 1f;
    public float spacing = 0.0005f; // Зазор между клетками
}