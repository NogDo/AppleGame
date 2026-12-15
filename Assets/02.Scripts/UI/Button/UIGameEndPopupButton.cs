using UnityEngine;
using UnityEngine.UI;

public class UIGameEndPopupButton : MonoBehaviour
{
    #region private 변수

    [SerializeField] private UIButtonPunch btnHome;
    [SerializeField] private UIButtonPunch btnRetry;

    #endregion

    private void Start()
    {
        btnHome.OnPunchClick += () => GameManager.Instance.ReturnMain();
        btnRetry.OnPunchClick += () => GameManager.Instance.Retry();
    }
}
