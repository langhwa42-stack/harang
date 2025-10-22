using UnityEngine;
using UnityEngine.InputSystem; // 1. 새로운 Input System을 사용하기 위해 필수

// 2. Rigidbody2D 컴포넌트가 자동으로 추가되도록 설정
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    // 3. 인스펙터 창에서 이동 속도를 편하게 조절 가능
    [SerializeField]
    private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    // 4. 게임 시작 시 Rigidbody2D 정보를 가져와 rb 변수에 저장 (효율적)
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // 5. PlayerInput이 'Move' 액션을 감지하면 호출되는 함수 (public 필수!)
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // 6. 물리 효과는 FixedUpdate에서 처리해야 일관성이 유지됨
    private void FixedUpdate()
    {
        // 7. 계산된 이동 방향으로 속도를 적용해 캐릭터를 움직임
        rb.linearVelocity = moveInput * moveSpeed;
    }
}