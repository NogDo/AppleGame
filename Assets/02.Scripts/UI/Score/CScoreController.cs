using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class CScoreController : MonoBehaviour
{
    #region private 변수

    [SerializeField] private CGameSceneManager gameSceneManager;
    [SerializeField] private CTimerController timerController;
    [SerializeField] private TextMeshProUGUI tmpScore;
    [SerializeField] private TextMeshProUGUI tmpScroeEndPopup;

    #endregion

    private void Start()
    {
        gameSceneManager.OnScoreChanged += ChangeScoreText;
        GameManager.Instance.OnGameEnd += SetEndPopupScore;
    }

    /// <summary>
    /// 점수 텍스트를 변경
    /// </summary>
    /// <param name="score">현재 점수</param>
    private void ChangeScoreText(int score)
    {
        tmpScore.text = score.ToString();
    }

    /// <summary>
    /// 게임 종료 팝업창의 스코어를 설정한다.
    /// </summary>
    private void SetEndPopupScore()
    {
        // 타임어택 모드일경우 종료창에 걸린 시간을 보여준다.
        if (GameManager.Instance.GameMode == EGameMode.TIMEATTACK)
        {
            tmpScroeEndPopup.text = timerController.CurrentTime.ToString("F3");
        }
        // 다른 모드의 경우 달성 점수를 보여준다.
        else
        {
            tmpScroeEndPopup.text = tmpScore.text;
        }

    }
}
