using UnityEngine;

public class UIPanelControl : MonoBehaviour
{
    #region private 변수

    [SerializeField] private GameObject[] oArrMainPanel;
    [SerializeField] private GameObject[] oArrSelectModePanel;
    [SerializeField] private GameObject[] oArrGamePanel;

    #endregion

    private void Start()
    {
        GameManager.Instance.OnGameStart += OnGameStart;
        GameManager.Instance.OnGameEnd += OnGameEnd;
        GameManager.Instance.OnReturnMain += OnReturnMain;
        GameManager.Instance.OnEnterSelectPanel += OnEnterSelectPanel;

        Init();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= OnGameStart;
            GameManager.Instance.OnGameEnd -= OnGameEnd;
            GameManager.Instance.OnReturnMain -= OnReturnMain;
            GameManager.Instance.OnEnterSelectPanel -= OnEnterSelectPanel;
        }
    }

    /// <summary>
    /// 어플리케이션 처음 실행시 초기화
    /// </summary>
    private void Init()
    {
        SetMainPanelActive(true);
        SetSelectPanelActive(false);
        SetGamePanelActive(false);
    }

    /// <summary>
    /// 게임이 시작됐을 때 패널 컨트롤
    /// </summary>
    private void OnGameStart()
    {
        SetMainPanelActive(false);
        SetSelectPanelActive(false);
        SetGamePanelActive(true);
    }

    /// <summary>
    /// 게임이 끝났을 때 패널 컨트롤
    /// </summary>
    private void OnGameEnd()
    {
        
    }

    /// <summary>
    /// 메인으로 돌아갔을 때 패널 컨트롤
    /// </summary>
    private void OnReturnMain()
    {
        SetMainPanelActive(true);
        SetSelectPanelActive(false);
        SetGamePanelActive(false);
    }

    /// <summary>
    /// 게임 모드 선택 화면으로 갔을 때
    /// </summary>
    private void OnEnterSelectPanel()
    {
        SetMainPanelActive(false);
        SetSelectPanelActive(true);
        SetGamePanelActive(false);
    }

    /// <summary>
    /// 메인 패널의 Active 상태를 지정
    /// </summary>
    /// <param name="active">Active 여부</param>
    private void SetMainPanelActive(bool active)
    {
        for (int i = 0; i < oArrMainPanel.Length; i++)
        {
            oArrMainPanel[i].SetActive(active);
        }
    }

    /// <summary>
    /// 게임 패널의 Active 상태를 지정
    /// </summary>
    /// <param name="active">Active 여부</param>
    private void SetGamePanelActive(bool active)
    {
        for (int i = 0; i < oArrGamePanel.Length; i++)
        {
            oArrGamePanel[i].SetActive(active);
        }
    }

    /// <summary>
    /// 게임 모드 선택 패널의 Active 상태를 지정
    /// </summary>
    /// <param name="active">Active 여부</param>
    private void SetSelectPanelActive(bool active)
    {
        for (int i = 0; i < oArrSelectModePanel.Length; i++)
        {
            oArrSelectModePanel[i].SetActive(active);
        }
    }
}
