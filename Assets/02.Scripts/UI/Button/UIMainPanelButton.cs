using UnityEngine;
using UnityEngine.UI;

public class UIMainPanelButton : MonoBehaviour
{
    #region private 변수

    [SerializeField] private UIButtonPunch btnStart;

    #endregion

    private void Start()
    {
        btnStart.OnPunchClick += () => GameManager.Instance.EnterSelectPanel();
    }
}
