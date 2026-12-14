using UnityEngine;

public class PlayerWinState : PlayerState
{
    public PlayerWinState(Player player) : base(player)
    {

    }


    public override void Enter()
    {
        m_Player.RPC_PlayAnimation(AnimationState.Win);
    }
}
