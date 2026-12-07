using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CScreenshotTaker : MonoBehaviour
{
    #region private 변수

    // 스크린샷 촬영 키
    [SerializeField] private Key captureKey = Key.F12;

    #endregion

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current[captureKey].wasPressedThisFrame)
        {
            TakeScreenshot();
        }
    }

    /// <summary>
    /// 현재 게임 화면을 실제 렌더링 해상도 그대로 프로젝트 루트 폴더에 PNG로 저장
    /// </summary>
    private void TakeScreenshot()
    {
        string strFileName = $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        ScreenCapture.CaptureScreenshot(strFileName);
        Debug.Log($"스크린샷 저장: {strFileName}");
    }
}
