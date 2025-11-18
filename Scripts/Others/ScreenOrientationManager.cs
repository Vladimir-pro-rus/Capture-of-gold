using UnityEngine;

public class ScreenOrientationManager : MonoBehaviour
{
    [Header("Настройки")]
    public ScreenOrientation targetOrientation = ScreenOrientation.LandscapeLeft;
    public bool lockOrientationOnStart = true;

    private void Start()
    {
        if (lockOrientationOnStart)
        {
            SetOrientation(targetOrientation);
        }
    }

    public void SetOrientation(ScreenOrientation orientation)
    {
        Screen.orientation = orientation;
    }

    // Методы для удобства вызова из UI или других скриптов
    public void SetLandscape() => SetOrientation(ScreenOrientation.LandscapeLeft);
    public void SetPortrait() => SetOrientation(ScreenOrientation.Portrait);
}