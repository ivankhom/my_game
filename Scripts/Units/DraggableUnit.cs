using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableUnit : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private UnitAI unitAI;
    
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 startPosition;
    private bool isDragging = false;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        if (unitAI == null)
            unitAI = GetComponent<UnitAI>();
        
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = rectTransform.anchoredPosition;
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        isDragging = true;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (canvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        isDragging = false;
        
        // Проверяем, есть ли объект под курсором
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            GameObject hitObject = eventData.pointerCurrentRaycast.gameObject;
            
            // Проверяем, враг ли это (ищем EnemyAI)
            EnemyAI enemy = hitObject.GetComponent<EnemyAI>();
            
            if (enemy != null)
            {
                // Если отпустили на враге - говорим ИИ атаковать этого врага
                if (unitAI != null)
                {
                    unitAI.SetTarget(enemy.transform);
                    Debug.Log($"Отряд {name} направлен на врага: {enemy.name}");
                }
            }
            else
            {
                Debug.Log("Объект не является врагом");
            }
        }
        else
        {
            Debug.Log("Отпустили в пустоту");
        }
        
        rectTransform.anchoredPosition = startPosition;
    }
    
    public void CancelDrag()
    {
        if (isDragging)
        {
            rectTransform.anchoredPosition = startPosition;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            isDragging = false;
        }
    }

    // Метод для установки Canvas (можно вызвать из другого скрипта)
    public void SetCanvas(Canvas newCanvas)
    {
        canvas = newCanvas;
    }
}