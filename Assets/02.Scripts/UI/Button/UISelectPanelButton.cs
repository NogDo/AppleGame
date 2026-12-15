using UnityEngine;
using UnityEngine.UI;

public class UISelectPanelButton : MonoBehaviour
{
    #region private 변수

    [SerializeField] private UIButtonPunch btnClassic;
    [SerializeField] private UIButtonPunch btnTimeAttack;
    [SerializeField] private UIButtonPunch btnNoneTime;
    [SerializeField] private UIButtonPunch btnColRow;
    [SerializeField] private GameObject oColRowSettingPopup;

    #endregion

    private void Start()
    {
        btnClassic.OnPunchClick += () => GameManager.Instance.GameStart(EGameMode.CLASSIC);
        btnTimeAttack.OnPunchClick += () => GameManager.Instance.GameStart(EGameMode.TIMEATTACK);
        btnNoneTime.OnPunchClick += () => GameManager.Instance.GameStart(EGameMode.NONETIME);
        btnColRow.OnPunchClick += () => oColRowSettingPopup.SetActive(true);
    }
}