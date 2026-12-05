using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CGameSceneAppleSelector : MonoBehaviour
{
    #region private 변수

    [Header ("드래그 관련")]
    [SerializeField] private CGameSceneAppleCreator appleCreator;
    [SerializeField] private CDragController dragController;

    [Header ("Material")]
    [SerializeField] private Material matDefault;
    [SerializeField] private Material matOutline;

    [Header ("점수 관련")]
    [SerializeField] private CGameSceneManager gameSceneManager;

    private CGameSceneApple[] arrApple;
    private List<CGameSceneApple> _listSelectedApple = new List<CGameSceneApple>(GameRule.GameSceneAppleCount);

    #endregion

    private void Start()
    {
        arrApple = appleCreator.GetApples();

        dragController.OnDrag += Select;
        dragController.OnDragEnd += CheckScore;

        GameManager.Instance.OnGameEnd += SetAppleDefaultMaterial;
        GameManager.Instance.OnRetry += SetAppleDefaultMaterial;
    }

    private void OnDestroy()
    {
        dragController.OnDrag -= Select;
        dragController.OnDragEnd -= CheckScore;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameEnd -= SetAppleDefaultMaterial;
            GameManager.Instance.OnRetry -= SetAppleDefaultMaterial;
        }
    }

    /// <summary>
    /// 드래그 도중 영역안에 들어온 사과들을 선택한다.
    /// </summary>
    /// <param name="dragArea">드래그 영역</param>
    private void Select(Rect dragArea)
    {
        for (int i = 0; i < arrApple.Length; i++)
        {
            if (dragArea.Contains(arrApple[i].transform.localPosition))
            {
                arrApple[i].SetMaterial(matOutline);
            }

            else
            {
                arrApple[i].SetMaterial(matDefault);
            }
        }
    }

    /// <summary>
    /// 드래그를 마쳤을 때 영역안에 있는 사과들의 점수를 합쳐 비교한다.
    /// </summary>
    /// <param name="dragArea">드래그 영역</param>
    private void CheckScore(Rect dragArea)
    {
        // 선택된 사과 리스트 Clear
        _listSelectedApple.Clear();

        int sum = 0;

        // 영역 안 사과들의 총합을 구함
        for (int i = 0; i < arrApple.Length; i++)
        {
            // 영역 안에 있는지 판단
            if (dragArea.Contains(arrApple[i].transform.localPosition))
            {
                // TODO : 연출을 추가했을때는 사과가 Active를 유지한 상태로 연출을 진행하고 나중에 Active가 비활성화됨, 따라서 이미 제거한 사과인지 추가 검증 필요
                // 활성화된 사과인지 판단
                if (arrApple[i].gameObject.activeSelf)
                {
                    sum += arrApple[i].Number;
                    _listSelectedApple.Add(arrApple[i]);
                }
            }
        }

        // 목표 숫자라면 비활성화
        if (sum == GameRule.TargetNumber)
        {
            for (int i = 0; i < _listSelectedApple.Count; i++)
            {
                _listSelectedApple[i].gameObject.SetActive(false);
            }

            gameSceneManager.AddScore(_listSelectedApple.Count);
        }

        // Material을 일반으로 되돌리기
        for (int i = 0; i < _listSelectedApple.Count; i++)
        {
            _listSelectedApple[i].SetMaterial(matDefault);
        }
    }

    /// <summary>
    /// 사과의 Material을 전부 기본으로 설정
    /// </summary>
    private void SetAppleDefaultMaterial()
    {
        for (int i = 0; i < arrApple.Length; i++)
        {
            arrApple[i].SetMaterial(matDefault);
        }
    }
}