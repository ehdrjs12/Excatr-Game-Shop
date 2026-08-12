using UnityEngine;
using UnityEngine.UI;

public class DevelopmentResultUI : MonoBehaviour
{
    public GameObject resultPanel;

    public Text resultText;

    private DevelopmentTeam currentTeam;


    // =========================================================
    // 발표 결과 표시
    // =========================================================

    public void ShowResult(
        DevelopmentTeam team
    )
    {
        currentTeam = team;


        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }


        int likes =
            team.CalculateFinalLikes();


        if (resultText != null)
        {
            resultText.text =
                "좋아요 " +
                likes +
                "개";
        }


        Debug.Log(
            "발표 결과 화면: 좋아요 " +
            likes +
            "개"
        );
    }


    // =========================================================
    // 결과 확인
    // =========================================================

    public void ConfirmResult()
    {
        if (currentTeam == null)
        {
            return;
        }


        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }


        currentTeam.ClearTeam();
        currentTeam = null;
    }
}