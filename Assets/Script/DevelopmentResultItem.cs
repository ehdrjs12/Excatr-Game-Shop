using UnityEngine;
using UnityEngine.EventSystems;

public class DevelopmentResultItem :
    MonoBehaviour,
    IPointerClickHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector2 originalPosition;

    private bool isSelected = false;

    // 현재 선택된 개발 결과물
    public static DevelopmentResultItem CurrentSelectedResult = null;

    // 이 게임을 만든 개발팀
    public DevelopmentTeam developmentTeam;


    private void Awake()
    {
        rectTransform =
            GetComponent<RectTransform>();

        canvas =
            GetComponentInParent<Canvas>();


        originalPosition =
            rectTransform.anchoredPosition;


        canvasGroup =
            GetComponent<CanvasGroup>();


        if (canvasGroup == null)
        {
            canvasGroup =
                gameObject.AddComponent<CanvasGroup>();
        }
    }


    // =========================================================
    // 완성된 게임 클릭
    // =========================================================

    public void OnPointerClick(
        PointerEventData eventData
    )
    {
        Debug.Log(
            "개발된 게임을 클릭했습니다."
        );


        // 이미 선택되어 있다면 무시
        if (isSelected)
        {
            return;
        }


        // 다른 게임을 들고 있다면 무시
        if (
            CurrentSelectedResult != null
        )
        {
            Debug.Log(
                "이미 다른 개발 결과물을 들고 있습니다."
            );

            return;
        }


        // 선택
        isSelected = true;

        CurrentSelectedResult =
            this;


        // 커서를 따라가기 위해
        // Raycast 차단 해제
        canvasGroup.blocksRaycasts =
            false;


        Debug.Log(
            "개발된 게임을 선택했습니다."
        );
    }


    // =========================================================
    // 커서 따라가기
    // =========================================================

    private void Update()
    {
        if (!isSelected)
        {
            return;
        }


        MoveToMouse();
    }


    private void MoveToMouse()
    {
        if (canvas == null)
        {
            return;
        }


        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();


        Vector2 localPoint;

        Camera eventCamera = null;


        if (
            canvas.renderMode !=
            RenderMode.ScreenSpaceOverlay
        )
        {
            eventCamera =
                canvas.worldCamera;
        }


        bool success =
            RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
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
    // 발표 공간에 들어갈 때
    // =========================================================

    public void StartPresentation()
    {
        isSelected = false;


        if (
            CurrentSelectedResult == this
        )
        {
            CurrentSelectedResult =
                null;
        }


        canvasGroup.blocksRaycasts =
            false;


        Debug.Log(
            "개발된 게임을 발표합니다."
        );
    }
}