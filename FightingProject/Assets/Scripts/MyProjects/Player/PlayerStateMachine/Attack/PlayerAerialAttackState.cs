using UnityEngine;

/// <summary>
/// 空中技
/// </summary>
public class PlayerAerialAttackState : PlayerAttackState
{
    public PlayerAerialAttackState(Player player) : base(player,AnimationState.AerialAttack)
    {

    }

    protected override AttackData Data => m_Player.AerialAttackData;

    protected override bool IsFinished()
    {
        return m_Player.IsAerialAttackFinished();
    }
}
