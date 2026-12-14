using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CGameSceneAppleSelector : MonoBehaviour
{
    #region private 변수

    [Header("드래그 관련")]
    [SerializeField] private CGameSceneAppleCreator appleCreator;
    [SerializeField] private CDragController dragController;

    [Header("Material")]
    [SerializeField] private Material matDefault;
    [SerializeField] private Material matOutline;
    [SerializeField] private Material matFade;

    [Header("점수 관련")]
    [SerializeField] private CGameSceneManager gameSceneManager;

    private List<CGameSceneApple> _lApples;
    private List<CGameSceneApple> _listSelectedApple = new List<CGameSceneApple>(GameRule.GameSceneColRowModMaxCols * GameRule.GameSceneColRowModMaxRows);

    #endregion

    private void Start()
    {
        _lApples = appleCreator.GetApples();

        dragController.OnDrag += Select;
        dragController.OnDragEnd += CheckScore;

        GameManager.Instance.OnGameEnd += SetAppleDefaultMaterial;
        GameManager.Instance.OnRetry += SetAppleDefaultMaterial;
        GameManager.Instance.OnGameStart += SetAppleDefaultMaterial;
    }

    private void OnDestroy()
    {
        dragController.OnDrag -= Select;
        dragController.OnDragEnd -= CheckScore;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameEnd -= SetAppleDefaultMaterial;
            GameManager.Instance.OnRetry -= SetAppleDefaultMaterial;
            GameManager.Instance.OnGameStart -= SetAppleDefaultMaterial;
        }
    }

    /// <summary>
    /// 드래그 도중 영역안에 들어온 사과들을 선택한다.
    /// </summary>
    /// <param name="dragArea">드래그 영역</param>
    private void Select(Rect dragArea)
    {
        for (int i = 0; i < _lApples.Count; i++)
        {
            // 연출 진행중인 사과는 건너뛰기
            if (_lApples[i].IsPopped)
            {
                continue;
            }

            if (dragArea.Contains(_lApples[i].transform.localPosition))
            {
                _lApples[i].SetMaterial(matOutline);
            }

            else
            {
                _lApples[i].SetMaterial(matDefault);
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
        for (int i = 0; i < _lApples.Count; i++)
        {
            // 영역 안에 있는지 판단
            if (dragArea.Contains(_lApples[i].transform.localPosition))
            {
                // 연출이 진행된 사과인지 판단
                // 연출이 진행됐다면, 이미 점수를 얻은 사과기때문에 실행 X
                if (_lApples[i].IsPopped == false)
                {
                    sum += _lApples[i].Number;
                    _listSelectedApple.Add(_lApples[i]);
                }
            }
        }

        // 목표 숫자라면 연출 활성화
        if (sum == GameRule.TargetNumber)
        {
            // 연출 활성화 및 불투명 Material 적용
            for (int i = 0; i < _listSelectedApple.Count; i++)
            {
                _listSelectedApple[i].Pop();
                _listSelectedApple[i].SetMaterial(matFade);
            }

            gameSceneManager.AddScore(_listSelectedApple.Count);

            // 타임어택 모드 완료 여부 체크
            if (GameManager.Instance.GameMode == EGameMode.TIMEATTACK)
            {   
                // 목표 점수를 달성했는지 체크
                if (gameSceneManager.GetCurrentScore() >= GameRule.TimeAttackTargetNumber)
                {
                    GameManager.Instance.GameEnd(EGameEndReason.TIMEATTACKCLEAR);
                }
            }

            // 남은 사과 체크
            if (gameSceneManager.GetCurrentScore() == GameRule.CurrentAppleCount)
            {
                GameManager.Instance.GameEnd(EGameEndReason.CLEAR);
            }

            // 조합이 가능한지 체크
            if (CheckCanMove() == false)
            {
                GameManager.Instance.GameEnd(EGameEndReason.NOMOREMOVE);
            }

            // Material을 일반으로 돌릴필요 없어서 return.
            return;

        }

        // Material을 일반으로 되돌리기
        for (int i = 0; i < _listSelectedApple.Count; i++)
        {
            _listSelectedApple[i].SetMaterial(matDefault);
        }
    }

    /// <summary>
    /// 가능한 조합이 있는지 체크
    /// </summary>
    private bool CheckCanMove()
    {
        int cols = GameRule.CurrentCols;
        int rows = GameRule.CurrentRows;
        int[] colSum = new int[cols];

        for (int top = 0; top < rows; top++)
        {
            // 행배열 초기화
            Array.Clear(colSum, 0, cols);

            for (int bottom = top; bottom < rows; bottom++)
            {
                // Top to Bottom으로 더하면서 검사
                for (int col = 0; col < cols; col++)
                {
                    CGameSceneApple apple = _lApples[bottom * cols + col];

                    if (apple.IsPopped == false)
                    {
                        colSum[col] += apple.Number;
                    }
                }

                // Left to Right로 더하면서 검사
                for (int left = 0; left < cols; left++)
                {
                    int horizontalSum = 0;

                    for (int right = left; right < cols; right++)
                    {
                        horizontalSum += colSum[right];

                        // 타겟 넘버면 조합이 가능하다는 것이니 True 반환
                        if (horizontalSum == GameRule.TargetNumber)
                        {
                            return true;
                        }

                        // 타겟 넘버를 넘었다면, 좌로 넓히는건 중단
                        if (horizontalSum > GameRule.TargetNumber)
                        {
                            break;
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 사과의 Material을 전부 기본으로 설정
    /// </summary>
    private void SetAppleDefaultMaterial()
    {
        for (int i = 0; i < _lApples.Count; i++)
        {
            _lApples[i].SetMaterial(matDefault);
        }
    }
}
