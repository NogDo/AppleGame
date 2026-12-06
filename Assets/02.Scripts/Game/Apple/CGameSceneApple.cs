using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;

public class CGameSceneApple : MonoBehaviour, IAppleSetting
{
    #region private 변수

    [Header("연출 관련")]
    [SerializeField] private MMF_Player mmfPop;

    [Header("숫자 관련")]
    [SerializeField] private SpriteRenderer spriteRendererNumber;

    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody2D;

    private Vector2 _v2OriginPos;
    private Vector2 _v2OriginSize;

    #endregion

    #region public 변수

    /// <summary>
    /// 사과 숫자
    /// </summary>
    /// <value></value>
    public int Number { get; private set; }

    /// <summary>
    /// Pop 연출 진행 여부
    /// </summary>
    /// <value></value>
    public bool IsPopped { get; private set; }

    #endregion

    
    public void Numbering(int number, Sprite sprNumber)
    {
        Number = number;

        spriteRendererNumber.sprite = sprNumber;
    }

    public void SetLayout(Vector2 position, Vector2 size)
    {
        transform.localPosition = position;
        transform.localScale = new Vector3(size.x, size.x, size.x);

        _v2OriginPos = position;
        _v2OriginSize = size;
    }

    /// <summary>
    /// 초기 설정
    /// </summary>
    public void Init()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// 연출로 변경했던 값 초기화
    /// </summary>
    public void ResetState()
    {
        // 진행중이던 연출 효과 중지
        mmfPop.StopFeedbacks();

        // 리지드바디 중력 영향 안받는 Body로 변경 및 속도 제거
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody2D.linearVelocity = Vector2.zero;
        _rigidbody2D.angularVelocity = 0.0f;

        // 회전, 위치, 크기값 초기화
        transform.localRotation = Quaternion.identity;
        transform.localPosition = _v2OriginPos;
        transform.localScale = new Vector3(_v2OriginSize.x, _v2OriginSize.x, _v2OriginSize.x);

        // layer 설정 초기화
        _spriteRenderer.sortingOrder = 0;
        spriteRendererNumber.sortingOrder = 1;

        // 연출 진행 여부 초기화
        IsPopped = false;
    }

    /// <summary>
    /// Material을 적용한다.
    /// </summary>
    /// <param name="mat">적용할 Material</param>
    public void SetMaterial(Material mat)
    {
        if (_spriteRenderer.sharedMaterial == mat)
        {
            return;
        }

        _spriteRenderer.sharedMaterial = mat;
    }

    /// <summary>
    /// Pop 연출 실행
    /// </summary>
    public void Pop()
    {
        // 연출 진행
        IsPopped = true;
        
        // 물리 실행
        _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        
        // layer 위로
        _spriteRenderer.sortingOrder = 1;
        spriteRendererNumber.sortingOrder = 2;

        mmfPop.PlayFeedbacks();
    }

}
