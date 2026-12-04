

/// <summary>
/// 突進技
/// </summary>
public class PlayerChargeAttackState : PlayerAttackState
{
    public PlayerChargeAttackState(Player player) : base(player, AnimationState.ChargeAttack)
    {

    }

    protected override AttackData Data => m_Player.ChargeAttackData;

    protected override bool IsFinished()
    {
        return m_Player.IsChargeAttackFinished();
    }
}
