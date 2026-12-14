using System;
using UnityEngine;

/// <summary>
/// 게임 전반을 관리하는 매니저 클래스
/// </summary>
public class GameManager : BaseSingleton<GameManager>
{
    #region public 변수

    // 게임 상태 구독
    public event Action OnGameStart;
    public event Action OnGameEnd;
    public event Action OnReturnMain;
    public event Action OnRetry;
    public event Action OnEnterSelectPanel;

    // 종료 상태
    public EGameEndReason GameEndReason { get; private set; }

    // 게임 모드
    public EGameMode GameMode { get; private set; }

    #endregion

    #region  private 변수



    #endregion

    protected override void Awake()
    {
        base.Awake();

        Application.targetFrameRate = 60;
    }

    protected override void OnApplicationQuit()
    {
        base.OnApplicationQuit();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    /// <summary>
    /// 사과 게임 시작
    /// </summary>
    /// <param name="gameMode">게임 모드</param>
    public void GameStart(EGameMode gameMode)
    {
        GameMode = gameMode;
        GameRule.SetBoardSize(gameMode);
        OnGameStart?.Invoke();
    }

    /// <summary>
    /// 사과 게임 종료
    /// </summary>
    /// <param name="endReason">게임 종료 상태</param>
    public void GameEnd(EGameEndReason endReason)
    {
        GameEndReason = endReason;
        OnGameEnd?.Invoke();
    }

    /// <summary>
    /// 메인 패널로 복귀
    /// </summary>
    public void ReturnMain()
    {
        OnReturnMain?.Invoke();
    }

    /// <summary>
    /// 게임 다시시작
    /// </summary>
    public void Retry()
    {
        OnRetry?.Invoke();
    }

    /// <summary>
    /// 게임 모드 선택 화면 진입
    /// </summary>
    public void EnterSelectPanel()
    {
        OnEnterSelectPanel?.Invoke();
    }
}