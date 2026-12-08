using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
/// <summary>
/// プレイヤーの移動、ジャンプ
/// </summary>
public class PlayerMoveMent 
{
    private CharacterController CharacterController;
    PlayerStatus Status;

    public PlayerMoveMent(CharacterController characterController,PlayerStatus playerStatus)
    {
        CharacterController = characterController;
        Status = playerStatus;
    }


    public void Move(Transform transform,Vector2 input, Transform camerapos)
    {

        Vector3 cameraForward = camerapos.forward;
        Vector3 cameraRight = camerapos.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 direction =
            cameraRight * input.x +
            cameraForward * input.y;

        direction = Vector3.ClampMagnitude(direction, 1f);

        CharacterController.Move(direction * Status.Speed * Time.deltaTime);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Status.RotateSpeed * Time.deltaTime
            );
        }
    }

    public void Jump()
    {
        Status.Velocity.y = Mathf.Sqrt(Status.JumpPower * -2f * Status.Gravity);
    }

    public bool IsGround()
    {
        return CharacterController.isGrounded;
    }

    public void Gravity()
    {
        if (CharacterController.isGrounded && Status.Velocity.y < 0)
        {
            Status.Velocity.y = -2f;

        }

        Status.Velocity.y += Status.Gravity * Time.deltaTime;
        CharacterController.Move(Status.Velocity * Time.deltaTime);
    }
}
