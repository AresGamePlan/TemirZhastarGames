using UnityEngine;

public partial class CameraManager: MonoBehaviour
{
    [Header("Настройки")]
    public float mouseSensitivity = 100f;
    public Transform cameraTarget; // Точка CameraPos внутри игрока

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate() // Используем LateUpdate для плавности следования за физикой
    {
        if (cameraTarget == null) return;

        // 1. Позиционирование
        transform.position = cameraTarget.position;

        // 2. Ввод мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        yRotation += mouseX; // Накапливаем и горизонтальный поворот

        // Применяем вращение к самой камере
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}