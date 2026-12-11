using UnityEngine;
using UnityEngine.UI;

public class UISelectPanelButton : MonoBehaviour
{
    #region private 변수

    [SerializeField] private Button btnClassic;
    [SerializeField] private Button btnTimeAttack;
    [SerializeField] private Button btnNoneTime;
    [SerializeField] private Button btnColRow;

    #endregion

    private void Start()
    {
        // TODO : 게임 START에 모드 지정하는 기능 추가.
        btnClassic.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.CLASSIC));
        btnTimeAttack.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.TIMEATTACK));
        btnNoneTime.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.NONETIME));
        btnColRow.onClick.AddListener(() => GameManager.Instance.GameStart(EGameMode.COLROW));
    }
}