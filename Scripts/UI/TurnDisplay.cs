using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;

    private void Start()
    {
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (GameManager.administrator != null && textComponent != null)
        {
            var player = GameManager.administrator.CurrentPlayer;
            textComponent.text = $"Ход игрока {player} " +
                $"\nХодов: {GameManager.administrator.Moves}";
        }
    }
}
