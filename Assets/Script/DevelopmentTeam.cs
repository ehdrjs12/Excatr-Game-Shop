using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DevelopmentTeam : MonoBehaviour, IPointerClickHandler
{
    // =========================================================
    // 팀 상태
    // =========================================================

    public bool hasPlanning = false;
    public bool isPlanning = false;

    // 앞재료
    public bool hasSoft = false;
    public bool hasGraphic = false;

    // 뒤재료
    public bool hasAdvice = false;
    public bool hasBlessing = false;

    // 개발 상태
    public bool isDeveloping = false;
    public bool isReadyToPresent = false;
    public bool isDiscarded = false;

    // 발표 완료 여부
    public bool hasPresented = false;


    // =========================================================
    // 개발 시간
    // =========================================================

    // 기획서 생성 후 경과 시간
    public float developmentElapsedTime = 0f;

    // 기획서가 생성된 실제 시간
    private float planningStartTime = -1f;


    // =========================================================
    // 좋아요
    // =========================================================

    // 기본 좋아요
    public int baseLikeCount = 10;

    // 현재 좋아요
    public int likeCount = 10;

    // 최종 좋아요
    public int finalLikeCount = 0;


    // =========================================================
    // 재료 투입 시간
    // =========================================================

    // -1이면 아직 투입되지 않음
    //
    // 소프트 / 그래픽:
    // 기획 전 투입이면 -1
    // 하지만 hasSoft / hasGraphic이 true이므로
    // "기획 전 투입"으로 판정 가능
    private float softTime = -1f;
    private float graphicTime = -1f;

    // 조언 / 가호
    private float adviceTime = -1f;
    private float blessingTime = -1f;


    // =========================================================
    // 프리팹
    // =========================================================

    // 기획서
    public GameObject planningDocumentPrefab;

    // 소프트 결과 이미지
    public GameObject softItemPrefab;

    // 그래픽 결과 이미지
    public GameObject graphicItemPrefab;

    // 조언 결과 이미지
    public GameObject adviceItemPrefab;

    // 가호 결과 이미지
    public GameObject blessingItemPrefab;


    // =========================================================
    // 모션 프리팹
    // =========================================================

    // 익냥이 기획 모션
    public GameObject planningMotionPrefab;

    // 소프트 투입 모션
    public GameObject softMotionPrefab;

    // 그래픽 투입 모션
    public GameObject graphicMotionPrefab;

    // 조언 투입 모션
    public GameObject adviceMotionPrefab;

    // 가호 투입 모션
    public GameObject blessingMotionPrefab;


    // =========================================================
    // 발표용 완성 게임
    // =========================================================

    // 5초 이후 생성되는 게임 결과물
    public GameObject developmentResultPrefab;

    // 결과물이 이미 생성되었는지
    private bool hasResultCreated = false;


    // =========================================================
    // 생성물 관리
    // =========================================================

    // 팀 내부에 생성된 기획서/재료/모션 등을 관리
    // 발표 후 이 목록만 삭제한다.
    private List<GameObject> generatedObjects =
        new List<GameObject>();


    // =========================================================
    // 시간 설정
    // =========================================================

    // 익냥이 기획 모션 시간
    public float planningTime = 1f;

    // 재료 모션 시간
    public float materialProcessTime = 0.5f;

    // 앞재료 적정 마지막 시간
    public float frontMaterialDeadline = 5f;

    // 뒤재료 적정 시작 시간
    public float backMaterialStartTime = 4f;

    // 뒤재료 적정 마지막 시간
    public float backMaterialDeadline = 7f;

    // 개발 폐기 시간
    public float discardTime = 10f;


    // =========================================================
    // 개발팀 클릭
    // =========================================================

    public void OnPointerClick(
        PointerEventData eventData
    )
    {
        // =====================================================
        // 익냥이가 선택되어 있는 경우
        // =====================================================

        DragItem selectedExcat =
            DragItem.CurrentSelectedExcat;


        if (selectedExcat != null)
        {
            Debug.Log(
                "선택한 익냥이를 개발팀에 보냅니다."
            );

            StartPlanning(
                selectedExcat.gameObject
            );

            return;
        }


        // =====================================================
        // 재료가 선택되어 있는 경우
        // =====================================================

        MaterialDragItem selectedMaterial =
            MaterialDragItem.CurrentSelectedMaterial;


        if (selectedMaterial != null)
        {
            Debug.Log(
                "선택한 재료를 개발팀에 투입합니다."
            );

            HandleMaterialClick(
                selectedMaterial
            );

            return;
        }


        Debug.Log(
            "현재 선택된 것이 없습니다."
        );
    }


    // =========================================================
    // 재료 처리
    // =========================================================

    private void HandleMaterialClick(
        MaterialDragItem material
    )
    {
        // =====================================================
        // 익냥이가 이 팀에서 기획 중이면
        // 이 팀에는 재료를 넣을 수 없음
        // =====================================================

        if (isPlanning)
        {
            Debug.Log(
                "익냥이가 기획 중이라 이 팀에는 재료를 넣을 수 없습니다."
            );

            // 재료를 돌려보내지 않는다.
            // 계속 커서를 따라다닐 수 있게 한다.
            return;
        }


        GameObject materialObject =
            material.gameObject;


        // =====================================================
        // 소프트
        // =====================================================

        if (
            materialObject.name.Contains(
                "SoftButton"
            )
        )
        {
            if (hasSoft)
            {
                Debug.Log(
                    "이미 소프트가 들어간 팀입니다."
                );

                material.ReturnToOriginalPosition();

                return;
            }


            // 커서 따라가기 종료
            material.StartMaterialProcess();


            // 투입을 시작한 순간 기록
            softTime =
                GetCurrentDevelopmentTime();


            hasSoft = true;


            Debug.Log(
                "소프트 투입 시작!"
            );

            Debug.Log(
                "소프트 투입 시간: " +
                GetMaterialTimeText(
                    softTime
                )
            );


            StartCoroutine(
                MaterialProcess(
                    materialObject,
                    "Soft"
                )
            );


            return;
        }


        // =====================================================
        // 그래픽
        // =====================================================

        if (
            materialObject.name.Contains(
                "GraphicButton"
            )
        )
        {
            if (hasGraphic)
            {
                Debug.Log(
                    "이미 그래픽이 들어간 팀입니다."
                );

                material.ReturnToOriginalPosition();

                return;
            }


            material.StartMaterialProcess();


            graphicTime =
                GetCurrentDevelopmentTime();


            hasGraphic = true;


            Debug.Log(
                "그래픽 투입 시작!"
            );

            Debug.Log(
                "그래픽 투입 시간: " +
                GetMaterialTimeText(
                    graphicTime
                )
            );


            StartCoroutine(
                MaterialProcess(
                    materialObject,
                    "Graphic"
                )
            );


            return;
        }


        // =====================================================
        // 선배의 조언
        // =====================================================

        if (
            materialObject.name.Contains(
                "AdviceButton"
            )
        )
        {
            if (hasAdvice)
            {
                Debug.Log(
                    "이미 선배의 조언이 들어간 팀입니다."
                );

                material.ReturnToOriginalPosition();

                return;
            }


            material.StartMaterialProcess();


            adviceTime =
                GetCurrentDevelopmentTime();


            hasAdvice = true;


            Debug.Log(
                "선배의 조언 투입 시작!"
            );

            Debug.Log(
                "조언 투입 시간: " +
                GetMaterialTimeText(
                    adviceTime
                )
            );


            StartCoroutine(
                MaterialProcess(
                    materialObject,
                    "Advice"
                )
            );


            return;
        }


        // =====================================================
        // 가호
        // =====================================================

        if (
            materialObject.name.Contains(
                "BlessingButton"
            )
        )
        {
            if (hasBlessing)
            {
                Debug.Log(
                    "이미 가호가 들어간 팀입니다."
                );

                material.ReturnToOriginalPosition();

                return;
            }


            material.StartMaterialProcess();


            blessingTime =
                GetCurrentDevelopmentTime();


            hasBlessing = true;


            Debug.Log(
                "가호 투입 시작!"
            );

            Debug.Log(
                "가호 투입 시간: " +
                GetMaterialTimeText(
                    blessingTime
                )
            );


            StartCoroutine(
                MaterialProcess(
                    materialObject,
                    "Blessing"
                )
            );


            return;
        }
    }


    // =========================================================
    // 재료 시간 표시용
    // =========================================================

    private string GetMaterialTimeText(
        float time
    )
    {
        // 기획서 생성 전
        if (time < 0f)
        {
            return "기획서 생성 전";
        }


        return time.ToString("F1") + "초";
    }


    // =========================================================
    // 현재 개발 시간
    // =========================================================

    private float GetCurrentDevelopmentTime()
    {
        // 아직 기획서가 없다면
        // 앞재료의 경우 "기획 전"으로 기록한다.
        if (!hasPlanning)
        {
            return -1f;
        }


        if (planningStartTime < 0f)
        {
            return -1f;
        }


        return Time.time -
               planningStartTime;
    }


    // =========================================================
    // 익냥이 기획 시작
    // =========================================================

    public void StartPlanning(
        GameObject excat
    )
    {
        if (hasPlanning)
        {
            Debug.Log(
                "이미 기획서가 있는 팀입니다."
            );

            return;
        }


        if (isPlanning)
        {
            Debug.Log(
                "익냥이가 이미 기획 중입니다."
            );

            return;
        }


        StartCoroutine(
            PlanningProcess(
                excat
            )
        );
    }


    // =========================================================
    // 익냥이 기획 과정
    // =========================================================

    private IEnumerator PlanningProcess(
        GameObject excat
    )
    {
        isPlanning = true;

        hasPlanning = false;

        DragItem.IsPlanning = true;


        // =====================================================
        // 익냥이 선택 종료
        // =====================================================

        DragItem dragItem =
            excat.GetComponent<DragItem>();


        if (dragItem != null)
        {
            dragItem.StartPlanningProcess();
        }


        // =====================================================
        // 기획 모션 생성
        // =====================================================

        GameObject motion =
            CreateTeamObject(
                planningMotionPrefab
            );


        Debug.Log(
            "익냥이가 기획 중입니다..."
        );


        // =====================================================
        // 1초 기획
        // =====================================================

        yield return new WaitForSeconds(
            planningTime
        );


        // =====================================================
        // 기획 모션 제거
        // =====================================================

        DestroyGeneratedObject(
            motion
        );


        // =====================================================
        // 기획서 생성
        // =====================================================

        CreatePlanningDocument();

        hasPlanning = true;


        Debug.Log(
            "기획서가 완성되었습니다!"
        );


        // =====================================================
        // 개발 타이머 시작
        // =====================================================

        StartDevelopmentTimer();


        // =====================================================
        // 익냥이 원래 자리
        // =====================================================

        if (dragItem != null)
        {
            dragItem.ReturnToOriginalPosition();
        }


        isPlanning = false;

        DragItem.IsPlanning = false;


        Debug.Log(
            "익냥이가 원래 자리로 돌아왔습니다."
        );
    }


    // =========================================================
    // 기획서 생성
    // =========================================================

    private void CreatePlanningDocument()
    {
        GameObject document =
            CreateTeamObject(
                planningDocumentPrefab
            );


        if (document == null)
        {
            Debug.LogWarning(
                "기획서 Prefab이 연결되지 않았습니다."
            );

            return;
        }


        Debug.Log(
            "개발팀에 기획서가 깔렸습니다!"
        );
    }


    // =========================================================
    // 개발 타이머 시작
    // =========================================================

    private void StartDevelopmentTimer()
    {
        developmentElapsedTime = 0f;

        isDeveloping = true;

        isReadyToPresent = true;

        isDiscarded = false;

        hasPresented = false;

        finalLikeCount = 0;

        likeCount =
            baseLikeCount;


        planningStartTime =
            Time.time;


        // 이전 기록 초기화
        softTime = -1f;
        graphicTime = -1f;

        adviceTime = -1f;
        blessingTime = -1f;


        hasResultCreated = false;


        Debug.Log(
            "기획서 생성 순간부터 개발 시간이 시작됩니다!"
        );
    }


    // =========================================================
    // 재료 투입 모션
    // =========================================================

    private IEnumerator MaterialProcess(
        GameObject materialObject,
        string materialType
    )
    {
        GameObject motionPrefab = null;


        // =====================================================
        // 모션 선택
        // =====================================================

        if (materialType == "Soft")
        {
            motionPrefab =
                softMotionPrefab;
        }
        else if (materialType == "Graphic")
        {
            motionPrefab =
                graphicMotionPrefab;
        }
        else if (materialType == "Advice")
        {
            motionPrefab =
                adviceMotionPrefab;
        }
        else if (materialType == "Blessing")
        {
            motionPrefab =
                blessingMotionPrefab;
        }


        // =====================================================
        // 모션 생성
        // =====================================================

        GameObject motion =
            CreateTeamObject(
                motionPrefab
            );


        Debug.Log(
            materialType +
            " 투입 모션 시작!"
        );


        // =====================================================
        // 0.5초
        // =====================================================

        yield return new WaitForSeconds(
            materialProcessTime
        );


        // =====================================================
        // 모션 제거
        // =====================================================

        DestroyGeneratedObject(
            motion
        );


        // =====================================================
        // 결과 이미지 생성
        // =====================================================

        if (materialType == "Soft")
        {
            CreateTeamObject(
                softItemPrefab
            );

            Debug.Log(
                "소프트 투입 완료!"
            );
        }
        else if (materialType == "Graphic")
        {
            CreateTeamObject(
                graphicItemPrefab
            );

            Debug.Log(
                "그래픽 투입 완료!"
            );
        }
        else if (materialType == "Advice")
        {
            CreateTeamObject(
                adviceItemPrefab
            );

            Debug.Log(
                "조언 투입 완료!"
            );
        }
        else if (materialType == "Blessing")
        {
            CreateTeamObject(
                blessingItemPrefab
            );

            Debug.Log(
                "가호 투입 완료!"
            );
        }


        // =====================================================
        // 재료 버튼 원래 자리
        // =====================================================

        MaterialDragItem dragItem =
            materialObject.GetComponent<
                MaterialDragItem
            >();


        if (dragItem != null)
        {
            dragItem.ReturnToOriginalPosition();
        }
    }


    // =========================================================
    // 팀 내부 오브젝트 생성
    // =========================================================

    private GameObject CreateTeamObject(
        GameObject prefab
    )
    {
        if (prefab == null)
        {
            return null;
        }


        GameObject obj =
            Instantiate(
                prefab,
                transform
            );


        RectTransform rect =
            obj.GetComponent<RectTransform>();


        if (rect != null)
        {
            rect.anchoredPosition =
                Vector2.zero;
        }


        generatedObjects.Add(
            obj
        );


        return obj;
    }


    // =========================================================
    // 생성된 오브젝트 제거
    // =========================================================

    private void DestroyGeneratedObject(
        GameObject obj
    )
    {
        if (obj == null)
        {
            return;
        }


        generatedObjects.Remove(
            obj
        );


        Destroy(
            obj
        );
    }


    // =========================================================
    // 개발 타이머
    // =========================================================

    private void Update()
    {
        if (!isDeveloping)
        {
            return;
        }


        // =====================================================
        // 현재 개발 시간
        // =====================================================

        developmentElapsedTime =
            Time.time -
            planningStartTime;


        // =====================================================
        // 5초
        // 게임 결과물 생성
        // =====================================================

        if (
            developmentElapsedTime >= 5f
            &&
            !hasResultCreated
        )
        {
            CreateDevelopmentResult();
        }


        // =====================================================
        // 10초
        // 개발 폐기
        // =====================================================

        if (
            developmentElapsedTime >=
            discardTime
        )
        {
            developmentElapsedTime =
                discardTime;

            isDeveloping = false;

            isReadyToPresent = true;

            isDiscarded = true;

            likeCount = 0;


            // 폐기된 게임도 발표할 수 있도록
            // 결과물이 없으면 생성
            CreateDevelopmentResult();


            Debug.Log(
                "10초가 지나 개발이 폐기되었습니다."
            );

            Debug.Log(
                "폐기된 개발도 발표해야 팀을 다시 사용할 수 있습니다."
            );
        }
    }


    // =========================================================
    // 발표용 개발 결과물 생성
    // =========================================================

    private void CreateDevelopmentResult()
    {
        if (hasResultCreated)
        {
            return;
        }

        if (developmentResultPrefab == null)
        {
            Debug.LogWarning(
                "완성 게임 Prefab이 연결되지 않았습니다."
            );

            return;
        }


        // =====================================================
        // 결과물 생성
        // =====================================================

        Transform resultParent =
            transform.parent;

        GameObject result =
            Instantiate(
                developmentResultPrefab,
                resultParent
            );


        // =====================================================
        // 개발팀 위치로 이동
        // =====================================================

        RectTransform resultRect =
            result.GetComponent<RectTransform>();


        RectTransform teamRect =
            GetComponent<RectTransform>();


        if (
            resultRect != null &&
            teamRect != null
        )
        {
            // 개발팀의 월드 위치를 그대로 사용
            resultRect.position =
                teamRect.position;
        }
        else
        {
            // UI가 아닌 경우를 대비
            result.transform.position =
                transform.position;
        }


        // =====================================================
        // 개발팀 연결
        // =====================================================

        DevelopmentResultItem resultItem =
            result.GetComponent<
                DevelopmentResultItem
            >();


        if (resultItem != null)
        {
            resultItem.developmentTeam =
                this;
        }
        else
        {
            Debug.LogWarning(
                "완성 게임 Prefab에 DevelopmentResultItem이 없습니다."
            );
        }


        hasResultCreated = true;


        Debug.Log(
            "개발팀 위치에 발표할 개발 결과물이 생성되었습니다!"
        );
    }


    // =========================================================
    // 최종 발표 판정
    // =========================================================

    public int CalculateFinalLikes()
    {
        Debug.Log(
            "발표 시간: " +
            developmentElapsedTime.ToString("F2") +
            "초"
        );

        Debug.Log(
            "소프트 시간: " +
            softTime.ToString("F2") +
            "초"
        );

        Debug.Log(
            "그래픽 시간: " +
            graphicTime.ToString("F2") +
            "초"
        );

        Debug.Log(
            "조언 시간: " +
            adviceTime.ToString("F2") +
            "초"
        );

        Debug.Log(
            "가호 시간: " +
            blessingTime.ToString("F2") +
            "초"
        );

        if (hasPresented)
        {
            return finalLikeCount;
        }


        // =====================================================
        // 10초 초과
        // =====================================================

        if (
            developmentElapsedTime >=
            discardTime
        )
        {
            finalLikeCount = 0;

            likeCount = 0;

            hasPresented = true;

            isDeveloping = false;

            isDiscarded = true;


            Debug.Log(
                "10초가 지나 좋아요가 0개입니다."
            );


            return finalLikeCount;
        }


        // =====================================================
        // 재료가 하나라도 빠짐
        // =====================================================

        if (
            !hasSoft ||
            !hasGraphic ||
            !hasAdvice ||
            !hasBlessing
        )
        {
            finalLikeCount = 0;

            likeCount = 0;

            hasPresented = true;

            isDeveloping = false;


            Debug.Log(
                "재료가 하나라도 빠져 있어 좋아요가 0개입니다."
            );


            return finalLikeCount;
        }


        // =====================================================
        // 기본 좋아요 10개
        // =====================================================

        int result =
            baseLikeCount;


        // =====================================================
        // 앞재료 세트
        //
        // 소프트 + 그래픽
        //
        // 기획서 생성 전 ~ 기획서 후 5초
        //
        // 둘 중 하나라도 실패하면 -2
        // =====================================================

        bool softCorrect =
            IsFrontMaterialCorrect(
                softTime,
                hasSoft
            );


        bool graphicCorrect =
            IsFrontMaterialCorrect(
                graphicTime,
                hasGraphic
            );


        if (
            !softCorrect ||
            !graphicCorrect
        )
        {
            result -= 2;


            Debug.Log(
                "앞재료 타이밍 실수: 좋아요 -2"
            );
        }
        else
        {
            Debug.Log(
                "앞재료 타이밍 성공!"
            );
        }


        // =====================================================
        // 뒤재료 세트
        //
        // 조언 + 가호
        //
        // 4초 ~ 7초
        //
        // 둘 중 하나라도 실패하면 -2
        // =====================================================

        bool adviceCorrect =
            IsBackMaterialCorrect(
                adviceTime,
                hasAdvice
            );


        bool blessingCorrect =
            IsBackMaterialCorrect(
                blessingTime,
                hasBlessing
            );


        if (
            !adviceCorrect ||
            !blessingCorrect
        )
        {
            result -= 2;


            Debug.Log(
                "뒤재료 타이밍 실수: 좋아요 -2"
            );
        }
        else
        {
            Debug.Log(
                "뒤재료 타이밍 성공!"
            );
        }


        // =====================================================
        // 발표 타이밍
        // =====================================================

        float presentationTime =
            developmentElapsedTime;


        // 0 ~ 1초
        if (
            presentationTime >= 0f &&
            presentationTime < 1f
        )
        {
            result -= 4;


            Debug.Log(
                "발표가 너무 빠릅니다: 좋아요 -4"
            );
        }

        // 1 ~ 2초
        else if (
            presentationTime >= 1f &&
            presentationTime < 2f
        )
        {
            result -= 3;


            Debug.Log(
                "발표 타이밍 감점: 좋아요 -3"
            );
        }

        // 2 ~ 3초
        else if (
            presentationTime >= 2f &&
            presentationTime < 3f
        )
        {
            result -= 2;


            Debug.Log(
                "발표 타이밍 감점: 좋아요 -2"
            );
        }

        // 3 ~ 4초
        else if (
            presentationTime >= 3f &&
            presentationTime < 4f
        )
        {
            result -= 1;


            Debug.Log(
                "발표 타이밍 감점: 좋아요 -1"
            );
        }

        // 4 ~ 7초
        else if (
            presentationTime >= 4f &&
            presentationTime < 7f
        )
        {
            Debug.Log(
                "발표 타이밍 성공!"
            );
        }

        // 7 ~ 8초
        else if (
            presentationTime >= 7f &&
            presentationTime < 8f
        )
        {
            result -= 1;


            Debug.Log(
                "발표가 늦었습니다: 좋아요 -1"
            );
        }

        // 8 ~ 9초
        else if (
            presentationTime >= 8f &&
            presentationTime < 9f
        )
        {
            result -= 2;


            Debug.Log(
                "발표가 늦었습니다: 좋아요 -2"
            );
        }

        // 9 ~ 10초
        else if (
            presentationTime >= 9f &&
            presentationTime < 10f
        )
        {
            result -= 3;


            Debug.Log(
                "발표가 매우 늦었습니다: 좋아요 -3"
            );
        }


        // =====================================================
        // 최소 0
        // =====================================================

        result =
            Mathf.Max(
                result,
                0
            );


        finalLikeCount =
            result;

        likeCount =
            result;

        hasPresented = true;

        isDeveloping = false;


        Debug.Log(
            "================================"
        );

        Debug.Log(
            "최종 좋아요: " +
            finalLikeCount +
            "개"
        );

        Debug.Log(
            "================================"
        );


        return finalLikeCount;
    }


    // =========================================================
    // 앞재료 판정
    // =========================================================

    private bool IsFrontMaterialCorrect(
        float materialTime,
        bool materialExists
    )
    {
        if (!materialExists)
        {
            return false;
        }


        // 기획서 생성 전에 넣었다면 정상
        if (materialTime < 0f)
        {
            return true;
        }


        // 기획서 생성 후 5초까지 정상
        if (
            materialTime <=
            frontMaterialDeadline
        )
        {
            return true;
        }


        return false;
    }


    // =========================================================
    // 뒤재료 판정
    // =========================================================

    private bool IsBackMaterialCorrect(
        float materialTime,
        bool materialExists
    )
    {
        if (!materialExists)
        {
            return false;
        }


        // 기획서 생성 후 4~7초
        if (
            materialTime >=
            backMaterialStartTime
            &&
            materialTime <=
            backMaterialDeadline
        )
        {
            return true;
        }


        return false;
    }


    // =========================================================
    // 발표 후 외부에서 호출
    // =========================================================

    public void ClearTeam()
    {
        StartCoroutine(
            ResetTeamAfterPresentation()
        );
    }


    // =========================================================
    // 발표 후 팀 초기화
    // =========================================================

    private IEnumerator ResetTeamAfterPresentation()
    {
        // 결과 말풍선 등을 보여줄 시간을 확보
        yield return new WaitForSeconds(
            0.1f
        );


        Debug.Log(
            "개발팀을 초기화합니다."
        );


        // =====================================================
        // 팀 내부에서 우리가 만든 오브젝트만 삭제
        // =====================================================

        for (
            int i =
                generatedObjects.Count - 1;
            i >= 0;
            i--
        )
        {
            GameObject obj =
                generatedObjects[i];


            if (obj != null)
            {
                Destroy(
                    obj
                );
            }
        }


        generatedObjects.Clear();


        // =====================================================
        // 상태 초기화
        // =====================================================

        hasPlanning = false;

        isPlanning = false;


        hasSoft = false;

        hasGraphic = false;

        hasAdvice = false;

        hasBlessing = false;


        isDeveloping = false;

        isReadyToPresent = false;

        isDiscarded = false;

        hasPresented = false;


        // =====================================================
        // 시간 초기화
        // =====================================================

        developmentElapsedTime = 0f;

        planningStartTime = -1f;


        // =====================================================
        // 재료 시간 초기화
        // =====================================================

        softTime = -1f;

        graphicTime = -1f;

        adviceTime = -1f;

        blessingTime = -1f;


        // =====================================================
        // 좋아요 초기화
        // =====================================================

        likeCount =
            baseLikeCount;

        finalLikeCount = 0;


        // =====================================================
        // 결과물 상태 초기화
        // =====================================================

        hasResultCreated = false;


        Debug.Log(
            "개발팀 초기화 완료!"
        );

        Debug.Log(
            "새로운 개발을 시작할 수 있습니다."
        );
    }
}