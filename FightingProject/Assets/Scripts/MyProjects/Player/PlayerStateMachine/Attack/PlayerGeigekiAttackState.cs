using UnityEngine;

//迎撃攻撃
public class PlayerGeigekiAttackState : PlayerAttackState
{
    public PlayerGeigekiAttackState(Player player) : base(player,AnimationState.GeigekiAttack)
    {

    }

    protected override AttackData Data => m_Player.GeigekiAttackData;

    protected override bool IsFinished()
    {
        return m_Player.IsGeigekiAttackFinished();
    }
}
