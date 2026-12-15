using System;
using System.Collections;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonPunch : MonoBehaviour
{
    #region private 변수

    [Header("연출 관련")]
    [SerializeField] private MMF_Player mmfPunch;

    private Button _btn;

    // 버튼 클릭 동작 관련
    private IEnumerator _coInvokeClick;
    private WaitForSecondsRealtime _waitForSecondsRealtime;
    [SerializeField] private float _fInvokeDelay = 0.15f;

    #endregion

    #region public 변수

    public event Action OnPunchClick;

    #endregion


    private void Awake()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(OnPointerDown);

        _waitForSecondsRealtime = new WaitForSecondsRealtime(_fInvokeDelay);
    }

    private void OnDisable()
    {
        // 연출 도중 비활성화되면 크기가 어중간하게 남지 않도록 초기화
        if (mmfPunch != null)
        {
            mmfPunch.StopFeedbacks();
            mmfPunch.RestoreInitialValues();
        }

        // 시간 초기화
        _waitForSecondsRealtime.Reset();


        _coInvokeClick = null;
    }

    /// <summary>
    /// 버튼을 눌렀을 때 Punch 연출을 재생하고, 이후 버튼 동작을 실행
    /// </summary>
    public void OnPointerDown()
    {
        // 이미 코루틴이 실행중인지 체크
        if (_coInvokeClick != null)
        {
            return;
        }

        // 연출 실행
        PlayPunch();
        
        // 코루틴 실행
        _coInvokeClick = OnClickButton();
        StartCoroutine(_coInvokeClick);
    }

    /// <summary>
    /// Punch 연출을 처음부터 다시 재생한다.
    /// </summary>
    public void PlayPunch()
    {
        if (mmfPunch == null)
        {
            return;
        }

        mmfPunch.PlayFeedbacks();
    }

    /// <summary>
    /// 버튼을 클릭했을 때 연출이 나오다 이후 동작 실행
    /// </summary>
    private IEnumerator OnClickButton()
    {
        yield return _waitForSecondsRealtime;

        _coInvokeClick = null;

        // 버튼 눌렀을때 이뤄져야할 동작 실행
        OnPunchClick?.Invoke();
    }
}
