using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Класс для общего расчёта координат
// Хранит конфигурационные параметры сетки
// Содержит стартовые позиции игроков
// Определяет размеры и параметры сетки
public class HexGridConfig : MonoBehaviour
{
    [Header("Стартовые позиции игроков")]
    [SerializeField] private Vector2Int _player1Start = new Vector2Int(2, 2);
    [SerializeField] private Vector2Int _player2Start = new Vector2Int(12, 7);

    public Vector2Int Player1StartPosition { get; private set; }
    public Vector2Int Player2StartPosition { get; private set; }


    public float hexWidth = 1f;
    public float hexHeight = 1f;
    public float spacing = 0.1f;

    public static int totalWidth { get; private set; }
    public static int totalHeight { get; private set; }
    public static float HorizontalStep { get; private set; }
    public static float VerticalStep { get; private set; }

    void Awake()
    {
        //if (GridGenerator.GridInstance == null) return;

        //HorizontalStep = hexWidth * Mathf.Sqrt(3) / 2 + spacing;
        //VerticalStep = hexHeight * 0.75f;

        //int gridWidth = GridGenerator.GridInstance.GridWidth;
        //int gridHeight = GridGenerator.GridInstance.GridHeight;
        //int seaBorder = GridGenerator.GridInstance.SeaBorder;

        //totalWidth = gridWidth + 2 * seaBorder;
        //totalHeight = gridHeight + 2 * seaBorder;

        //Player1StartPosition = _player1Start;
        //Player2StartPosition = _player2Start;
    }
}
