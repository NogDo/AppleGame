using UnityEngine;
using UnityEngine.UI;

public class UITimerImageControl : MonoBehaviour
{
    #region private 변수
    
    [SerializeField] private CTimerController timerController;

    private Image _imgFill;

    #endregion

    private void Awake()
    {
        _imgFill = GetComponent<Image>();
    }

    private void Start()
    {
        timerController.OnValueChanged += ChangeImageSize;
        timerController.OnValueSet += Fill100;
    }

    private void OnDestroy()
    {
        if (timerController != null)
        {
            timerController.OnValueChanged -= ChangeImageSize;
            timerController.OnValueSet -= Fill100;
        }
    }

    /// <summary>
    /// 남은 시간에 따라 이미지 크기를 변경한다
    /// </summary>
    /// <param name="time">남은 시간</param>
    private void ChangeImageSize(float time)
    {
        // 타임어택 모드의 경우 타이머 바를 움직이지 않음
        if (GameManager.Instance.GameMode == EGameMode.TIMEATTACK)
        {
            return;
        }

        // 남은 시간 비율 적용
        _imgFill.fillAmount = time / GameRule.GameTime;
    }

    /// <summary>
    /// 타이머 게이지를 전부 채운다.
    /// </summary>
    /// <param name="time">남은 시간, 안씀</param>
    private void Fill100(float time)
    {
        _imgFill.fillAmount = 1.0f;
    }
}
