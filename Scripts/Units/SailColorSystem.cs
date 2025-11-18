using UnityEngine;

public class SailColorSystem : MonoBehaviour
{
    [Header("Настройки материалов")]
    [Tooltip("0 - Белый, 1 - Чёрный")]
    [SerializeField] private Material[] sailColorPresets; // Хранит варианты материалов для парусов

    [Header("Объекты парусов")]
    [SerializeField] private Renderer[] sailRenderers; // Ссылки на визуальные компоненты парусов

    private Material[] originalSailMaterials; // Хранит оригинальные материалы парусов до изменения

    void Awake()
    {
        // Сохраняем оригинальные материалы всех парусов
        CacheOriginalMaterials();
    }

    public void ApplyColorToAllSails(int colorIndex)
    {
        if (!ValidateComponents()) return;

        colorIndex = Mathf.Clamp(colorIndex, 0, sailColorPresets.Length - 1);
        Material selectedMaterial = sailColorPresets[colorIndex];

        foreach (var renderer in sailRenderers)
        {
            if (renderer != null)
            {
                renderer.material = selectedMaterial;
            }
        }
    }

    //public void ResetAllSailsToOriginal()
    //{
    //    if (!ValidateComponents()) return;

    //    for (int i = 0; i < sailRenderers.Length; i++)
    //    {
    //        if (sailRenderers[i] != null)
    //        {
    //            sailRenderers[i].material = originalSailMaterials[i];
    //        }
    //    }
    //}

    private void CacheOriginalMaterials()
    {
        if (sailRenderers == null || sailRenderers.Length == 0) return;

        originalSailMaterials = new Material[sailRenderers.Length];
        for (int i = 0; i < sailRenderers.Length; i++)
        {
            if (sailRenderers[i] != null)
            {
                originalSailMaterials[i] = sailRenderers[i].material;
            }
        }
    }

    private bool ValidateComponents()
    {
        bool isValid = true;

        if (sailRenderers == null || sailRenderers.Length == 0)
        {
            Debug.LogError("Не назначены объекты парусов!", this);
            isValid = false;
        }

        if (sailColorPresets == null || sailColorPresets.Length == 0)
        {
            Debug.LogError("Не назначены материалы парусов!", this);
            isValid = false;
        }

        return isValid;
    }

//#if UNITY_EDITOR
//    [ContextMenu("Тест: Белые паруса")]
//    private void TestWhiteSails() => ApplyColorToAllSails(0);

//    [ContextMenu("Тест: Чёрные паруса")]
//    private void TestBlackSails() => ApplyColorToAllSails(1);
//#endif
}
