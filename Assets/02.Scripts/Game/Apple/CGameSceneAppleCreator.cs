using System;
using System.Collections.Generic;
using UnityEngine;

using Random = UnityEngine.Random;

public class CGameSceneAppleCreator : MonoBehaviour
{
    #region private 변수

    [Header("생성할 사과 프리팹, 숫자")]
    [SerializeField] private CGameSceneApple applePrefab;
    [SerializeField] private Sprite[] _sprArrNumber;

    [Header("사과가 생성될 공간")]

    [SerializeField] private Transform tfAppleParent;

    // 배치 관련
    private Vector3 _v3GridLeftTop;
    private Vector3 _v3GridRightBottom;

    // 사과 Pool
    private CGameSceneApple[] _arrApplePool;
    private readonly List<CGameSceneApple> _lActiveApple = new List<CGameSceneApple>(GameRule.GameSceneColRowModMaxCols * GameRule.GameSceneColRowModMaxRows);
    private int[] _nArrNumber;

    // 현재 Col Row 값
    private int _nCurrentCols;
    private int _nCurrentRows;

    #endregion

    private void Awake()
    {
        SetAnchor();
        SetPool();
    }

    private void OnEnable()
    {
        PrepareBoard();
        NumberSetting();
    }

    private void Start()
    {
        GameManager.Instance.OnRetry += NumberSetting;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnRetry -= NumberSetting;
        }
    }

    /// <summary>
    /// Apple Grid 정렬할 공간 위치값 설정
    /// </summary>
    private void SetAnchor()
    {
        Rect safeArea = Screen.safeArea;
        Camera mainCamera = Camera.main;
        float z = -mainCamera.transform.position.z;

        // Anchor min, max값 구하기
        Vector3 min = mainCamera.ScreenToWorldPoint(new Vector3(safeArea.xMin, safeArea.yMin, z));
        Vector3 max = mainCamera.ScreenToWorldPoint(new Vector3(safeArea.xMax, safeArea.yMax, z));

        // 사과가 배치될 Anchor 꼭지점
        _v3GridLeftTop = new Vector3(Mathf.Lerp(min.x, max.x, 0.1f), Mathf.Lerp(min.y, max.y, 0.85f), min.z);
        _v3GridRightBottom = new Vector3(Mathf.Lerp(min.x, max.x, 0.9f), Mathf.Lerp(min.y, max.y, 0.05f), min.z);
    }

    /// <summary>
    /// 사과 배열 생성
    /// </summary>
    private void SetPool()
    {
        int maxCount = GameRule.GameSceneColRowModMaxCols * GameRule.GameSceneColRowModMaxRows;
        _arrApplePool = new CGameSceneApple[maxCount];
        _nArrNumber = new int[maxCount];

        for (int i = 0; i < _arrApplePool.Length; i++)
        {
            CGameSceneApple apple = Instantiate(applePrefab, tfAppleParent);
            apple.Init();

            _arrApplePool[i] = apple;
        }
    }

    /// <summary>
    /// 판 크기가 바뀌었다면 사과를 다시 배치
    /// </summary>
    private void PrepareBoard()
    {
        if (_nCurrentCols == GameRule.CurrentCols && _nCurrentRows == GameRule.CurrentRows)
        {
            return;
        }

        _nCurrentCols = GameRule.CurrentCols;
        _nCurrentRows = GameRule.CurrentRows;
        int count = GameRule.CurrentAppleCount;


        // 사용할 사과만 등록 후 남는 사과는 비활성화
        _lActiveApple.Clear();
        for (int i = 0; i < _arrApplePool.Length; i++)
        {
            bool isUse = i < count;
            _arrApplePool[i].gameObject.SetActive(isUse);

            if (isUse)
            {
                _lActiveApple.Add(_arrApplePool[i]);
            }
        }

        ArrangeInGrid();
    }


    /// <summary>
    /// 사과 배치
    /// </summary>
    private void ArrangeInGrid()
    {
        // 사과 크기 및 배치 간격 구하기
        float safeWidth = _v3GridRightBottom.x - _v3GridLeftTop.x;
        float safeHeight = _v3GridLeftTop.y - _v3GridRightBottom.y;

        int cols = GameRule.CurrentCols;
        int rows = GameRule.CurrentRows;
        float ratio = GameRule.AppleSpacingRatio;

        // 사과간 간격에 따른 사과 이미지 크기 계산
        float appleSize = Mathf.Min(safeWidth / (cols + (cols - 1) * ratio), (safeHeight / (rows + (rows - 1) * ratio)));
        float spacing = appleSize * ratio;

        // 그리드 전체 크기 및 영역 중앙 정렬용 여백
        float gridWidth = cols * appleSize + (cols - 1) * spacing;
        float gridHeight = rows * appleSize + (rows - 1) * spacing;

        float offsetX = (safeWidth - gridWidth) * 0.5f;
        float offsetY = (safeHeight - gridHeight) * 0.5f;

        Vector2 nativeSize = _lActiveApple[0].GetComponent<SpriteRenderer>().sprite.bounds.size;
        float scale = appleSize / Mathf.Max(nativeSize.x, nativeSize.y);
        Vector2 appleScale = new(scale, scale);

        // 배치
        int index = 0;
        for (int row = 0; row < GameRule.CurrentRows; row++)
        {
            for (int col = 0; col < GameRule.CurrentCols; col++)
            {
                float x = _v3GridLeftTop.x + offsetX + col * (appleSize + spacing) + appleSize * 0.5f;
                float y = _v3GridLeftTop.y - offsetY - row * (appleSize + spacing) - appleSize * 0.5f;

                _lActiveApple[index].SetLayout(new Vector2(x, y), appleScale);
                index++;
            }
        }
    }

    /// <summary>
    /// 사과 숫자 세팅
    /// </summary>
    private void NumberSetting()
    {
        // 숫자 셔플
        Shuffle();

        // 사과에 번호 할당
        for (int i = 0; i < _lActiveApple.Count; i++)
        {
            _lActiveApple[i].ResetState();
            _lActiveApple[i].Numbering(_nArrNumber[i], _sprArrNumber[_nArrNumber[i] - 1]);
            _lActiveApple[i].gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 번호 셔플
    /// </summary>
    private void Shuffle()
    {
        // 1 ~ 9까지 번호 할당
        int count = _lActiveApple.Count;
        int numberCount = GameRule.CurrentAppleCount / 9;
        int index = 0;
        for (int i = 0; i < 9; i++)
        {
            int number = i * numberCount;

            for (int j = 0; j < numberCount; j++)
            {
                _nArrNumber[number + j] = i + 1;
                index++;
            }
        }

        // 번호할당 후 남은 공간은 합이 10이 되도록 쌍으로 채움
        while (count - index >= 2)
        {
            int randNum = Random.Range(1, 6);
            _nArrNumber[index++] = randNum;
            _nArrNumber[index++] = 10 - randNum;
        }

        // 홀수로 남았다면 랜덤 숫자 채우기
        if (index < count)
        {
            _nArrNumber[index] = Random.Range(1, 10);
        }

        // 번호를 섞는다.
        // Fisher-Yates Shuffle 알고리즘
        for (int i = _lActiveApple.Count - 1; i > 0; i--)
        {
            int randIndex = Random.Range(0, i + 1);

            int temp = _nArrNumber[i];
            _nArrNumber[i] = _nArrNumber[randIndex];
            _nArrNumber[randIndex] = temp;
        }
    }

    /// <summary>
    /// 생성된 Apple 배열을 반환한다.
    /// </summary>
    /// <returns></returns>
    public List<CGameSceneApple> GetApples()
    {
        return _lActiveApple;
    }
}
