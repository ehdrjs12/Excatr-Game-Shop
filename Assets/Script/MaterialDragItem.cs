using UnityEngine;
using UnityEngine.EventSystems;

public class MaterialDragItem : MonoBehaviour, IPointerClickHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector2 originalPosition;

    // 현재 이 재료가 선택되어 있는지
    private bool isSelected = false;

    // 현재 플레이어가 들고 있는 재료
    public static MaterialDragItem CurrentSelectedMaterial = null;


    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        originalPosition = rectTransform.anchoredPosition;

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }


    // =========================================================
    // 재료를 클릭
    // =========================================================

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log(gameObject.name + " 클릭됨!");

        // 이미 선택된 재료라면 무시
        if (isSelected)
            return;

        // 다른 재료를 들고 있다면 선택하지 않음
        if (CurrentSelectedMaterial != null)
        {
            Debug.Log(
                "이미 다른 재료를 들고 있습니다."
            );

            return;
        }

        // 이 재료를 현재 선택된 재료로 등록
        isSelected = true;

        CurrentSelectedMaterial = this;

        // 커서를 따라가는 동안 다른 UI 클릭을 막지 않음
        canvasGroup.blocksRaycasts = false;

        Debug.Log(
            gameObject.name + " 선택됨!"
        );
    }


    // =========================================================
    // 선택된 동안 커서를 따라감
    // =========================================================

    private void Update()
    {
        if (!isSelected)
            return;

        MoveToMouse();
    }


    private void MoveToMouse()
    {
        if (canvas == null)
            return;

        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();

        Vector2 localPoint;

        Camera eventCamera = null;

        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            eventCamera = canvas.worldCamera;
        }

        bool success =
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                Input.mousePosition,
                eventCamera,
                out localPoint
            );

        if (success)
        {
            rectTransform.anchoredPosition =
                localPoint;
        }
    }


    // =========================================================
    // 팀에 넣는 순간
    // =========================================================

    public void StartMaterialProcess()
    {
        isSelected = false;

        // 현재 선택된 재료가 자기 자신일 때만 해제
        if (CurrentSelectedMaterial == this)
        {
            CurrentSelectedMaterial = null;
        }

        // 이동 중인 재료는 클릭을 막지 않음
        canvasGroup.blocksRaycasts = false;

        Debug.Log(
            gameObject.name +
            " 투입 모션을 시작합니다."
        );
    }


    // =========================================================
    // 기존 코드와 호환
    // =========================================================

    public void SetDroppedSuccessfully()
    {
        isSelected = false;

        if (CurrentSelectedMaterial == this)
        {
            CurrentSelectedMaterial = null;
        }

        canvasGroup.blocksRaycasts = false;
    }


    // =========================================================
    // 원래 자리로 돌아가기
    // =========================================================

    public void ReturnToOriginalPosition()
    {
        rectTransform.anchoredPosition =
            originalPosition;

        isSelected = false;

        // ★ 중요
        // 다른 재료를 들고 있다면 그것까지 해제하지 않음
        if (CurrentSelectedMaterial == this)
        {
            CurrentSelectedMaterial = null;
        }

        // 다시 클릭 가능
        canvasGroup.blocksRaycasts = true;

        Debug.Log(
            gameObject.name +
            " 원래 자리로 돌아왔습니다."
        );
    }


    // =========================================================
    // 현재 선택 여부
    // =========================================================

    public bool IsSelected()
    {
        return isSelected;
    }
}