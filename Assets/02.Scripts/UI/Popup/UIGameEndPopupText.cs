using TMPro;
using UnityEngine;

public class UIGameEndPopupText : MonoBehaviour
{
    #region private 변수

    [SerializeField] private TextMeshProUGUI tmpGameover;

    #endregion

    private void OnEnable()
    {
        SetGameoverText();
    }

    /// <summary>
    /// 게임 오버 텍스트 설정
    /// </summary>
    private void SetGameoverText()
    {
        switch (GameManager.Instance.GameEndReason)
        {
            case EGameEndReason.TIMEOVER:
                tmpGameover.text = "타임 오버";
                break;

            case EGameEndReason.NOMOREMOVE:
                tmpGameover.text = "조합 불가능";
                break;

            case EGameEndReason.CLEAR:
                tmpGameover.text = "모두 완료";
                break;

            case EGameEndReason.TIMEATTACKCLEAR:
                tmpGameover.text = "타임어택 종료";
                break;
        }
    }
}
