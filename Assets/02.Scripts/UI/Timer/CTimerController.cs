using System;
using Unity.VisualScripting;
using UnityEngine;

public class CTimerController : MonoBehaviour
{
    #region public 변수

    public event Action<float> OnValueChanged;
    public event Action<float> OnValueSet;

    /// <summary>
    /// 현재 시간을 반환
    /// </summary>
    /// <value></value>
    public float CurrentTime
    {
        get { return _fCurrentTime; }
    }
    #endregion

    #region private 변수

    // 시간 관련
    private float _fCurrentTime = 0;
    private float _fInfiniteTime = 999;

    // 타이머 진행 관련
    private bool _isRunning = false;
    private EGameMode _eCurrentGameMdoe;

    #endregion

    private void OnEnable()
    {
        StartTimer();
    }

    private void Start()
    {
        GameManager.Instance.OnRetry += StartTimer;
        GameManager.Instance.OnGameEnd += StopTimer;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnRetry -= StartTimer;
            GameManager.Instance.OnGameEnd -= StopTimer;
        }
    }

    private void Update()
    {
        // 게임을 진행중이지 않으면 업데이트 X
        if (_isRunning == false)
        {
            return;
        }

        UpdateTime();
        EndCheck();
    }

    /// <summary>
    /// 게임 타이머를 시작한다.
    /// </summary>
    private void StartTimer()
    {
        switch (GameManager.Instance.GameMode)
        {
            case EGameMode.CLASSIC:
                _fCurrentTime = GameRule.GameTime;
                _eCurrentGameMdoe = EGameMode.CLASSIC;
                _isRunning = true;
                break;

            case EGameMode.TIMEATTACK:
                _fCurrentTime = 0.0f;
                _eCurrentGameMdoe = EGameMode.TIMEATTACK;
                _isRunning = true;
                OnValueSet?.Invoke(_fInfiniteTime);
                break;

            case EGameMode.NONETIME:
                _isRunning = false;
                _eCurrentGameMdoe = EGameMode.NONETIME;
                OnValueSet?.Invoke(_fInfiniteTime);
                break;

            case EGameMode.COLROW:
                _fCurrentTime = GameRule.GameTime;
                _eCurrentGameMdoe = EGameMode.COLROW;
                _isRunning = true;
                break;
        }
    }

    /// <summary>
    /// 남은 시간 업데이트
    /// </summary>
    private void UpdateTime()
    {
        // 타임어택
        if (_eCurrentGameMdoe == EGameMode.TIMEATTACK)
        {
            _fCurrentTime += Time.deltaTime;
        }
        // 타임어택을 제외한 모드
        else
        {
            _fCurrentTime -= Time.deltaTime;
            // 음수값 처리
            _fCurrentTime = Mathf.Max(0, _fCurrentTime);
        }


        OnValueChanged?.Invoke(_fCurrentTime);
    }

    /// <summary>
    /// 타이머가 종료됐는지 체크
    /// </summary>
    private void EndCheck()
    {
        // 남은 시간이 0초 보다 많다면 return
        if (_fCurrentTime > 0.0f)
        {
            return;
        }

        _isRunning = false;
        GameManager.Instance.GameEnd(EGameEndReason.TIMEOVER);
    }

    /// <summary>
    /// 타이머를 멈춘다.
    /// 타임어택 모드의 경우에 EndCheck에서 타이머를 멈추지 못하기 때문에 게임 종료시 StopTimer를 호출
    /// </summary>
    private void StopTimer()
    {
        _isRunning = false;
    }
}
