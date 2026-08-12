using UnityEngine;
using UnityEngine.EventSystems;

public class DragItem : MonoBehaviour, IPointerClickHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector2 originalPosition;

    // 현재 익냥이가 선택되어 있는지
    private bool isSelected = false;

    // 현재 플레이어가 들고 있는 익냥이
    public static DragItem CurrentSelectedExcat = null;

    // 현재 익냥이가 기획 중인지
    public static bool IsPlanning = false;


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
    // 익냥이 첫 번째 클릭
    // =========================================================

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("익냥이 클릭됨!");

        // 이미 선택된 익냥이라면 무시
        if (isSelected)
            return;

        // 다른 익냥이를 들고 있다면 무시
        if (CurrentSelectedExcat != null)
        {
            Debug.Log("이미 다른 익냥이를 선택하고 있습니다.");
            return;
        }

        // 현재 다른 익냥이가 기획 중이라면 선택하지 않음
        if (IsPlanning)
        {
            Debug.Log("다른 익냥이가 현재 기획 중입니다.");
            return;
        }

        // 현재 익냥이를 선택
        isSelected = true;

        CurrentSelectedExcat = this;

        // 커서를 따라가는 동안 다른 UI 클릭을 막지 않음
        canvasGroup.blocksRaycasts = false;

        Debug.Log("익냥이를 선택했습니다!");
    }


    // =========================================================
    // 선택된 익냥이가 커서를 따라감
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
    // 개발팀을 두 번째 클릭했을 때
    // =========================================================

    public void StartPlanningProcess()
    {
        // 커서 따라가기를 즉시 종료
        isSelected = false;

        // 현재 선택된 익냥이가 자기 자신이면 해제
        if (CurrentSelectedExcat == this)
        {
            CurrentSelectedExcat = null;
        }

        // 기획 중에는 다른 UI 클릭을 막지 않음
        canvasGroup.blocksRaycasts = false;

        Debug.Log(
            "익냥이가 개발팀으로 이동하기 시작합니다!"
        );
    }


    // =========================================================
    // 기획 완료 후 원래 자리로 돌아감
    // =========================================================

    public void ReturnToOriginalPosition()
    {
        rectTransform.anchoredPosition =
            originalPosition;

        isSelected = false;

        // 다른 익냥이를 선택한 상태라면 해제하지 않음
        if (CurrentSelectedExcat == this)
        {
            CurrentSelectedExcat = null;
        }

        canvasGroup.blocksRaycasts = true;

        Debug.Log(
            "익냥이가 원래 자리로 돌아왔습니다."
        );
    }


    // =========================================================
    // 선택 여부 확인
    // =========================================================

    public bool IsSelected()
    {
        return isSelected;
    }
}