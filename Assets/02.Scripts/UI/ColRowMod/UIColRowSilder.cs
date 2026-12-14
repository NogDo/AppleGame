using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIColRowSilder : MonoBehaviour
{
    #region private 변수

    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI tmpCount;

    #endregion

    private void Start()
    {
        slider.onValueChanged.AddListener(SetCount);
    }

    /// <summary>
    /// 지정한 Sldier의 값에따라 Text를 변경
    /// </summary>
    /// <param name="call"></param>
    private void SetCount(float call)
    {
        tmpCount.text = call.ToString();
    }

    /// <summary>
    /// Slider에 지정된 값을 가져온다.
    /// </summary>
    /// <returns></returns>
    public int GetSliderValue()
    {
        return Mathf.RoundToInt(slider.value);
    }
}
