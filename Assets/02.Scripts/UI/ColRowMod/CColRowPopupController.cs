using UnityEngine;

public class CColRowPopupController : MonoBehaviour
{
    #region private 변수

    [SerializeField] private UIColRowSilder colSlider;
    [SerializeField] private UIColRowSilder rowSlider;

    #endregion

    private void Start()
    {
        GameManager.Instance.OnGameStart += InActivePopup;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= InActivePopup;
        }
    }

    /// <summary>
    /// 최종적으로 결정된 Col Row값을 지정
    /// </summary>
    public void SetColRow()
    {
        GameRule.GameSceneColRowModCols = colSlider.GetSliderValue();
        GameRule.GameSceneColRowModRows = rowSlider.GetSliderValue();
    }

    /// <summary>
    /// ColRow설정 팝업창을 비활성화한다.
    /// </summary>
    private void InActivePopup()
    {
        gameObject.SetActive(false);
    }
}
