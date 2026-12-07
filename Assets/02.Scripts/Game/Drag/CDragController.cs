using System;
using UnityEngine;
using UnityEngine.InputSystem;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

public class CDragController : MonoBehaviour
{
    #region public 변수

    public event Action<Rect> OnDrag;
    public event Action<Rect> OnDragEnd;

    #endregion

    #region private 변수

    [SerializeField] private SpriteRenderer sprDragArea;

    // 드래그 관련
    private Vector2 _v2StartPosition;
    private Vector2 _v2EndPosition;
    private Rect _rectDragArea;
    private int _nActiveFingerId = -1;
    private bool _isDragEnable = true;

    // 메인 카메라
    private Camera _camMain;

    #endregion

    private void Awake()
    {
        _camMain = Camera.main;
    }

    private void OnEnable()
    {
        EnhancedTouch.EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouch.EnhancedTouchSupport.Disable();

        ResetValue();
    }

    private void Start()
    {
        GameManager.Instance.OnGameStart += EnableDrag;
        GameManager.Instance.OnRetry += EnableDrag;
        GameManager.Instance.OnGameEnd += DisableDrag;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= EnableDrag;
            GameManager.Instance.OnRetry -= EnableDrag;
            GameManager.Instance.OnGameEnd -= DisableDrag;
        }
    }

    private void Update()
    {   
        // 드래그 제어
        if (_isDragEnable == false)
        {
            return;
        }

        // 터치 가져오기
        var touches = EnhancedTouch.Touch.activeTouches;

        // 첫번재 터치만 유효하도록
        foreach (var touch in touches)
        {
            // 첫 터치만 등록
            if (_nActiveFingerId == -1 && touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                _nActiveFingerId = touch.finger.index;
                DragStart(touch.screenPosition);
            }
            // 첫 터치만 드래그 처리
            else if (touch.finger.index == _nActiveFingerId)
            {
                // 드래그
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    Drag(touch.screenPosition);
                }
                // 드래그 종료
                else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended)
                {
                    DragEnd(touch.screenPosition);

                    _nActiveFingerId = -1;
                }
            }
        }
    }

    /// <summary>
    /// 드래그 허용
    /// </summary>
    private void EnableDrag()
    {
        ResetValue();
        _isDragEnable = true;
    }

    /// <summary>
    /// 드래그 차단
    /// </summary>
    private void DisableDrag()
    {
        ResetValue();
        _isDragEnable = false;

        sprDragArea.gameObject.SetActive(false);
        sprDragArea.size = Vector2.zero;
    }

    /// <summary>
    /// 드래그 시작,
    /// 첫 터치 위치를 저장
    /// </summary>
    private void DragStart(Vector2 screenPosition)
    {
        _v2StartPosition = GetWorldPosition(screenPosition);
        _v2EndPosition = GetWorldPosition(screenPosition);

        sprDragArea.gameObject.SetActive(true);
    }

    /// <summary>
    /// 드래그
    /// </summary>
    private void Drag(Vector2 screenPosition)
    {
        _v2EndPosition = GetWorldPosition(screenPosition);

        Vector2 min = Vector2.Min(_v2StartPosition, _v2EndPosition);
        Vector2 max = Vector2.Max(_v2StartPosition, _v2EndPosition);
        _rectDragArea = new Rect(min, max - min);

        UpdateDragAreaVisual(_rectDragArea);

        OnDrag?.Invoke(_rectDragArea);
    }

    /// <summary>
    /// 드래그 종료,
    /// 마지막 터치 위치를 저장 및 처리
    /// </summary>
    private void DragEnd(Vector2 screenPosition)
    {
        _v2EndPosition = GetWorldPosition(screenPosition);

        Vector2 min = Vector2.Min(_v2StartPosition, _v2EndPosition);
        Vector2 max = Vector2.Max(_v2StartPosition, _v2EndPosition);
        _rectDragArea = new Rect(min, max - min);

        sprDragArea.gameObject.SetActive(false);
        sprDragArea.size = Vector2.zero;

        OnDragEnd?.Invoke(_rectDragArea);
    }

    /// <summary>
    /// 드래그 영역 SpriteRenderer를 Rect에 맞게 업데이트
    /// </summary>
    /// <param name="rect">Drag 영역 Rect</param>
    private void UpdateDragAreaVisual(Rect rect)
    {
        sprDragArea.transform.position = rect.center;
        sprDragArea.size = new Vector2(rect.width, rect.height);
    }

    /// <summary>
    /// 포인터 좌표를 월드 좌표로 변환
    /// </summary>
    private Vector2 GetWorldPosition(Vector2 screenPosition)
    {
        return _camMain.ScreenToWorldPoint(screenPosition);
    }

    /// <summary>
    /// 드래그 관련 변수 초기화
    /// </summary>
    private void ResetValue()
    {
        _nActiveFingerId = -1;
    }
}
