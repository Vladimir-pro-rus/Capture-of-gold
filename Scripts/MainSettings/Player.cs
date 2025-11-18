using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Основные настройки")]
    public int playerID = 1;
    public Color teamColor = Color.blue;
    public GameObject unitPrefab;

    [Header("Настройки парусов")]
    [Tooltip("0 - Белый, 1 - Чёрный")]
    [SerializeField] private int _selectedSailColorIndex = 0;

    [Header("Лимиты")]
    [SerializeField] private int _maxShips = 2;

    [Header("Текущие объекты")]
    [SerializeField] private List<ShipController> _ships = new List<ShipController>();

    // Определение противника
    public bool CanSpawnShip => _ships.Count < _maxShips;

    public int SelectedSailColorIndex
    {
        get => _selectedSailColorIndex;
        set => _selectedSailColorIndex = Mathf.Clamp(value, 0, 1);
    }

    void Start()
    {
        // Автоматическое назначение цвета при создании игрока
        AssignDefaultSailColor();
    }

    private void AssignDefaultSailColor()
    {
        // Выбор цвета игрока на основе его ID
        SelectedSailColorIndex = playerID % 2;
    }

    public void RegisterShip(ShipController ship)
    {

        if (ship == null && _ships.Contains(ship) || !CanSpawnShip) return;

        ship.owner = this;

        _ships.Add(ship);
    }
}
