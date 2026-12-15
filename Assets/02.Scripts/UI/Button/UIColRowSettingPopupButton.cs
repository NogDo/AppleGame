using System;
using UnityEngine;
using UnityEngine.UI;

public class UIColRowSettingPopupButton : MonoBehaviour
{
    #region private 변수

    [SerializeField] private UIButtonPunch btnStart;
    [SerializeField] private CColRowPopupController colRowController;

    #endregion

    private void Start()
    {
        btnStart.OnPunchClick += OnPressStartButton;
    }

    /// <summary>
    /// ColRow팝업창의 시작하기 버튼을 눌렀을 때 작동
    /// </summary>
    private void OnPressStartButton()
    {
        colRowController.SetColRow();
        GameManager.Instance.GameStart(EGameMode.COLROW);
    }
}
