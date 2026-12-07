using System;
using UnityEngine;

public class UIPopupControl : MonoBehaviour
{
    #region private 변수

    [SerializeField] private GameObject oGameEndPopup;

    #endregion

    private void Start()
    {
        GameManager.Instance.OnGameStart += OnGameStart;
        GameManager.Instance.OnGameEnd += OnGameEnd;
        GameManager.Instance.OnRetry += OnRetry;
        GameManager.Instance.OnReturnMain += OnReturnMain;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= OnGameStart;
            GameManager.Instance.OnGameEnd -= OnGameEnd;
            GameManager.Instance.OnRetry -= OnRetry;
            GameManager.Instance.OnReturnMain -= OnReturnMain;
        }

    }

    /// <summary>
    /// 게임이 시작됐을 때 팝업 컨트롤
    /// </summary>
    private void OnGameStart()
    {
        oGameEndPopup.SetActive(false);
    }

    /// <summary>
    /// 게임이 끝났을 때 팝업 컨트롤
    /// </summary>
    private void OnGameEnd()
    {
        oGameEndPopup.SetActive(true);
    }

    /// <summary>
    /// 게임을 재시작했을 때 팝업 컨트롤
    /// </summary>
    private void OnRetry()
    {
        oGameEndPopup.SetActive(false);
    }

    /// <summary>
    /// 메인으로 돌아갔을 때 팝업 컨트롤
    /// </summary>
    private void OnReturnMain()
    {
        oGameEndPopup.SetActive(false);
    }
}
