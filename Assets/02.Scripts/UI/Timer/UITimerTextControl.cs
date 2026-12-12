using TMPro;
using UnityEngine;
using UnityEngine.Timeline;

public class UITimerTextControl : MonoBehaviour
{
    #region private 변수

    [SerializeField] private CTimerController timerController;

    private TextMeshProUGUI _tmpTime;

    #endregion

    private void Awake()
    {
        _tmpTime = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        timerController.OnValueChanged += ChangeText;
        timerController.OnValueSet += ChangeText;
    }

    private void OnDestroy()
    {
        if (timerController != null)
        {
            timerController.OnValueChanged -= ChangeText;
            timerController.OnValueSet -= ChangeText;
        }
    }

    /// <summary>
    /// 현재 시간에 따라 텍스트를 변경한다.
    /// </summary>
    /// <param name="time">현재 시간</param>
    private void ChangeText(float time)
    {
        int displayTime = (GameManager.Instance.GameMode != EGameMode.TIMEATTACK)
                        ? Mathf.CeilToInt(time)
                        : Mathf.FloorToInt(time);

        _tmpTime.text = displayTime.ToString();
    }
}
