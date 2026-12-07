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
                tmpGameover.text = "Time Over";
                break;

            case EGameEndReason.NOMOREMOVE:
                tmpGameover.text = "No More Move";
                break;

            case EGameEndReason.CLEAR:
                tmpGameover.text = "Clear";
                break;
        }
    }
}
