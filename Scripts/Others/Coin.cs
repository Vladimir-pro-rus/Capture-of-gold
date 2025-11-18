using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UIElements;

public class Coin : MonoBehaviour
{
    [SerializeField] private float scaleFactor = 0.26f;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float floatHeight = 0.0015f;
    [SerializeField] private float floatSpeed = 1.0f;
    internal float Value = 1f;

    // Поля для переопределения данных из вне не нарушая принципы инкапсуляции
    public void SetRotationSpeed (float rSpeed) => rotationSpeed = rSpeed;
    public void SetFloatHeight (float height) => floatHeight = height;
    public void SetFloatSpeed (float speed) => floatSpeed = speed;

    private Vector3 startPosition;

    private void Start()
    {
        this.transform.localScale = transform.localScale * scaleFactor; // Уменьшаем масштаб монеты умножая её размер на понижающий коэф.
                                                                        // Это необходимость, т.к. монета при создании имеет родителя от которого получает характеристики
                                                                        // transform.localScale *= scaleFactor; - короткая версия
        startPosition = transform.localPosition;
        StartCoroutine(CoinAnimation());
    }

    // Автоматический вызов, при выполнении условий:
    // У обоих объектов есть Collider (2D или 3D)
    // Хотя бы у одного Collider включён параметр Is Trigger
    // У одного из объектов есть Rigidbody (для физического взаимодействия)
    private void OnTriggerEnter(Collider other) // other - содержит коллайдер того объекта, который вошёл в зону Is Trigger этого скрипта (в нашем случае монеты)
    {
        var unit = other.GetComponent<PirateController>(); // Реализация заточена под сбор только пиратами
                                                           // Для расширения функционала, нужно использовать абстракцию и наследование от UnitController в целом
        if (unit != null && unit.owner != null)
        {
            ScoreManager.Counter.AddScore(unit.owner.playerID);
            Destroy(this.gameObject); // this - необязательно, но так понятно, что уничтожается конкретно этот объект на которм скрипт
            ScoreManager.Counter.CheckGameOver();
        }
        else
         Debug.Log("Отсутствует юнит или присвоенное значение собственника"); 

    }

    private IEnumerator CoinAnimation ()
    {
        while (true) // Запускает бесконечный цикл выполнения анимации
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime); // Вращение вокруг оси Y

            // Плавное парение
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            transform.localPosition = new Vector3(startPosition.x, newY, startPosition.z);

            yield return null;
        }
    }
}
