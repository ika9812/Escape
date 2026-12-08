using UnityEngine;
/// <summary>
/// プレイヤーの移動時の処理
/// </summary>
public class MoveState : IPlayerState
{
    Player Player;

    public MoveState(Player player)
    {
        Player = player;
    }

    public void Enter()
    {
        Player.Animator.CrossFade("RUN00_F", 0.1f);

    }

    public void Update()
    {
        Vector2 input = Player.Input.MoveInput;
        bool isJump = Player.Input.IsJump;
        bool isGround = Player.Move.IsGround();

        Player.Move.Move(Player.transform,Player.Input.MoveInput,Player.CameraTransform);

        if(isJump && isGround)
        {
            Player.StateMachine.ChangeState(new JumpState(Player));
            return;
        }
        
        if(input.sqrMagnitude< 0.01f)
        {
            Player.StateMachine.ChangeState(new IdleState(Player));
            return;
        }
    }

    public void Exit()
    {

    }
}
