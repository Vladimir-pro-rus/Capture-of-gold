using UnityEngine;

public class SailColorChanger : MonoBehaviour
{
    [SerializeField] private Material[] overrideMaterials; // Новые материалы
    private Material originalMaterial;
    private Renderer targetRenderer; // Дословно: Целевой клиент

    void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        originalMaterial = targetRenderer.material; // Сохраняем оригинал
    }

    public void SetSailColor(int colorIndex)
    {
        if (overrideMaterials == null || overrideMaterials.Length == 0)
        {
            Debug.LogError("Override materials not assigned!");
            return;
        }

        int index = Mathf.Clamp(colorIndex, 0, overrideMaterials.Length - 1);
        targetRenderer.material = overrideMaterials[index];
    }

    public void ResetToOriginal()
    {
        targetRenderer.material = originalMaterial;
    }
}
