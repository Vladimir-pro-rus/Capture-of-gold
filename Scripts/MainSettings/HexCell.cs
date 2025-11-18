using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class CellEvent : UnityEvent<HexCell> { }

//HexCell - скрипт клетки, управляющий содержимым:
//Метод SetContent() для привязки объектов

public class HexCell : MonoBehaviour
{
    public enum CellType { Sea, Land }

    [Header("Позиции клеток")]
    public Vector2Int GridPosition;

    [Header("Настройки клеток")]
    [SerializeField] public CellType _cellType;
    [SerializeField] private bool _isImpassable;

    [Header("События")]
    public CellEvent OnContentChanged = new CellEvent();

    [Header("Debug")]
    [SerializeField] private List<ContentEntry> _contentDebug = new List<ContentEntry>();
    private Dictionary<Type, MonoBehaviour> _content = new Dictionary<Type, MonoBehaviour>();

    public CellType Type => _cellType; // Инкапсуляция

    private void Awake()
    {
        if (!gameObject.CompareTag("Cell"))
        {
            gameObject.tag = "Cell";
        }
    }

    #region Универсальная система контента

    // Проверяет клетку на предмет занятости клетки юнитом, или чем-то другим
    // Формирует данные о контенте в клетке в словарь
    public bool TrySetContent<T>(T content) where T : MonoBehaviour
    {
        if (content == null) return false;

        Type contentType = content.GetType();

        // Проверка для юнитов
        if (content is UnitController unit)
        {
            // Сравнивает тип юнита с типом клетки
            bool isCompatible = (unit.Category == UnitCategory.Naval && _cellType == CellType.Sea)
                             || (unit.Category == UnitCategory.Ground && _cellType == CellType.Land);

            if (!isCompatible)
            {
                Debug.Log($"Тип клетки {_cellType} не подходит для {unit.Category}");
                return false;
            }

            // Проверка на наличие других юнитов
            bool hasAnyUnit = _content.Keys.Any(t => typeof(UnitController).IsAssignableFrom(t));
            if (hasAnyUnit || _isImpassable)
            {
                Debug.Log("Клетка занята юнитом или непроходима");
                return false;
            }
        }
        else // Для не-юнитов
        {
            // Общая проверка занятости
            if (_content.ContainsKey(contentType) || _isImpassable)
            {
                Debug.Log("Клетка занята или непроходима");
                return false;
            }
        }

        // Запись в словарь
        _content[contentType] = content;
        UpdateDebugList();
        content.transform.SetParent(transform);
        return true;
    }

    // Возвращает информацию о содержании запрашиваемого контента в клетке от имени которой вызывается этот метод
    public T GetContent<T>() where T : MonoBehaviour // Ключевое слово "where", является ограничением обобщённого (generic) типа:
                                                     // <T> должен быть MonoBehaviour или его наследником, что
                                                     // гарантирует, что возвращаемый объект - компонент Unity
    {
        // Ищем в словаре значение по ключу Type
        _content.TryGetValue(typeof(T), out MonoBehaviour content); // TryGetValue - метод, для поиска в словаре
                                                                    // typeof(T) - получает Type для обобщённого параметра T


        return content as T; // Если content действительно типа T - возвращает объект
                             // Если нет - возвращает null без исключений
    }

    // Проверка словаря на наличие типа по ключу
    public bool HasContent<T>() where T : MonoBehaviour
    {
        return _content.ContainsKey(typeof(T));
    }

    // Очищает только переданный тип из словаря
    public void ClearContent(Type contentType)
    {
        if (_content.Remove(contentType, out var removedContent))
        {
            UpdateDebugList();
            removedContent?.transform.SetParent(null);
            OnContentChanged?.Invoke(this);
        }
    }

    // Очищает словарь полностью
    public void ClearAllContent()
    {
        foreach (var content in _content.Values)
        {
            if (content != null)
            {
                content.transform.SetParent(null);
            }
        }
        _content.Clear();
        OnContentChanged?.Invoke(this);
    }
    #endregion

    #region Отладка

    // Обновляет список контента, который содержиться в клетке, в инспекторе юнити
    private void UpdateDebugList()
    {
        _contentDebug.Clear();
        foreach (var pair in _content)
        {
            _contentDebug.Add(new ContentEntry
            {
                TypeName = pair.Key.Name,
                Content = pair.Value
            });
        }
    }

#if UNITY_EDITOR // UNITY_EDITOR - специальная константа, Чтобы код внутри блока работал только в редакторе и не попадал в финальную сборку игры
    private void OnValidate()
    {
        if (!Application.isPlaying) // Код выполнится только когда игра НЕ запущена
        {
            UpdateDebugList(); // Обновить список для отображения в инспекторе
        }
    }
#endif
    #endregion 
}

[System.Serializable]
public class ContentEntry
{
    public string TypeName;
    public MonoBehaviour Content;
    public GameObject ContentGameObject => Content != null ? Content.gameObject : null;
}
