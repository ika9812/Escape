using UnityEngine;
/// <summary>
/// プレイヤーのステート
/// </summary>
public interface IPlayerState
{
    void Enter();
    void Exit();
    void Update();
}   
/// <summary>
/// プレイヤーのステートマシン
/// </summary>
public class PlayerStateMachine 
{
    public IPlayerState CurrentState { get; private set; }

    public void ChangeState(IPlayerState newState)
    {
        CurrentState?.Exit();

        CurrentState = newState;

        CurrentState?.Enter();
    }

    public void Update()
    {
        CurrentState?.Update();
    }
}
