using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    // Dùng StringToHash để tối ưu hiệu suất, Unity không phải xử lý chuỗi mỗi frame
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int attackHash = Animator.StringToHash("Attack");

    private float currentSpeed = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Lấy input từ phím mũi tên hoặc A/D
        float moveInput = Mathf.Abs(Input.GetAxis("Horizontal"));

        // Tối ưu: Chỉ gọi SetFloat khi giá trị thực sự thay đổi
        if (moveInput != currentSpeed)
        {
            currentSpeed = moveInput;
            anim.SetFloat(speedHash, currentSpeed);
        }

        // Kích hoạt animation Attack khi bấm phím Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);
        }
    }
}