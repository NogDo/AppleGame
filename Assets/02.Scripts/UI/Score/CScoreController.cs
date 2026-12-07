using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class CScoreController : MonoBehaviour
{
    #region private 변수

    [SerializeField] private CGameSceneManager gameSceneManager;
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
        tmpScroeEndPopup.text = tmpScore.text;
    }
}
