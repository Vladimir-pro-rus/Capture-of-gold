using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Основные настройки камеры")]
    [SerializeField] private Joystick moveJoystick;
    [SerializeField] private float moveSpeed = 5f;

    [Header("Настройки поворота камеры")]
    [SerializeField] private Joystick rotateJoystick;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float maxVerticalAngle = 80f; // Ограничение угла наклона (ось X)
    [SerializeField] private float minVerticalAngle = -6f; // Ограничение угла наклона (ось X)

    [Header("Настройки позиции камеры")]
    [SerializeField] private Vector3 minPosition = new Vector3(-15f, -8f, -15f); // Ограничения позиции
    [SerializeField] private Vector3 maxPosition = new Vector3(15f, 5f, 15f);

    private float currentHorizontalAngle;
    private float currentVerticalAngle;

    private void Start()
    {
        CameraController camera = this;
        camera.transform.position = new Vector3(0f, 3f, -1f);
    }

    void Update()
    {
        if (moveJoystick != null && rotateJoystick != null)
        {
            // Перемещение
            Vector2 moveInput = moveJoystick.Direction;
            transform.Translate(
            moveInput.x * moveSpeed * Time.deltaTime,
            0,
            moveInput.y * moveSpeed * Time.deltaTime
        );

            // Поворот
            Vector2 rotateInput = rotateJoystick.Direction;
            
            currentHorizontalAngle += rotateInput.x * rotationSpeed * Time.deltaTime;
            
            currentVerticalAngle = Mathf.Clamp(
                currentVerticalAngle - rotateInput.y * rotationSpeed * Time.deltaTime,
                minVerticalAngle, // Ограничение угла поворота 
                maxVerticalAngle // Ограничение угла поворота 
            );

            transform.rotation = Quaternion.Euler(
                currentVerticalAngle,
                currentHorizontalAngle,
                0
            );

            // Ограничение позиции
            transform.position = new Vector3(
                Mathf.Clamp(transform.position.x, minPosition.x, maxPosition.x),
                Mathf.Clamp(transform.position.y, minPosition.y, maxPosition.y),
                Mathf.Clamp(transform.position.z, minPosition.z, maxPosition.z)
            );
        }
        else
        {
            Debug.LogError("Joystick не найден!");
        }
    }
}
