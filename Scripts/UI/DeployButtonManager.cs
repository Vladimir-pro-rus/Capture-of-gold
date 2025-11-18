using UnityEngine;
using UnityEngine.UI;

public class DeployButtonManager : MonoBehaviour
{
    public static DeployButtonManager ButtonController; // Контроллер, внутри которого находится кнопка

    [SerializeField] private Button deployButton; // Кнопка из инспектора
    private ShipController currentTarget; // Выбранный корабль

    public void DisablingButton () => deployButton.gameObject.SetActive(false); // Отключает кнопку

    private void Awake()
    {
        ButtonController = this; // Присвоение конкретно этого контроллера в переменную
        deployButton.gameObject.SetActive(false); // Отключение кнопки
    }

    // Обновление состояния клетки для высадки пирата с корабля
    public void UpdateButtonForShip(ShipController ship)
    {
        if (ship == null)
        {
            deployButton.gameObject.SetActive(false);
            return;
        }

        currentTarget = ship;
        deployButton.onClick.RemoveAllListeners();

        if (ShouldShowButton(ship))
        {
            SetupButton(ship);
        }
        else
        {
            deployButton.gameObject.SetActive(false);
        }
    }

    // Нужно ли показывать кнопку?
    private bool ShouldShowButton(ShipController ship)
    {
        return ship != null
            && ship.CanDeploy
            && ship.availablePirates > 0
            && GameManager.administrator.CanSelectUnit(ship.owner.playerID);
    }

    // Настройки кнопки (в т.ч. определение действие слушателя, при нажатии)
    private void SetupButton(ShipController ship)
    {
        deployButton.onClick.AddListener(() => {
            ship.DeployPirate(); // Запуск процесса высадки
            deployButton.gameObject.SetActive(false); // Скрываем кнопку сразу
        });

        deployButton.gameObject.SetActive(true);
        //Debug.Log($"Кнопка активирована для {ship.owner.playerID}");
    }
}

