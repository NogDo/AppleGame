using UnityEngine;
using UnityEngine.UI;

public class UISelectPanelButton : MonoBehaviour
{
    #region private 변수

    [SerializeField] private Button btnClassic;
    [SerializeField] private Button btnTimeAttack;
    [SerializeField] private Button btnNoneTime;
    [SerializeField] private Button btnColRow;
    [SerializeField] private GameObject oColRowSettingPopup;

    #endregion

    private void Start()
    {
        btnClassic.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.CLASSIC));
        btnTimeAttack.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.TIMEATTACK));
        btnNoneTime.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.NONETIME));
        // TODO : ColRow모드는 게임을 바로 시작하지 않고 행, 열을 지정할 수 있는 팝업창이 뜨도록
        btnColRow.onClick.AddListener(() => oColRowSettingPopup.SetActive(true));
    }
}