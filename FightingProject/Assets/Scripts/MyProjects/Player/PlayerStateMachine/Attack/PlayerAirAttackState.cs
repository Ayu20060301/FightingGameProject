using UnityEngine;

//空中攻撃
public class PlayerAirAttackState : PlayerAttackState
{
    private enum Phase
    {
        Attack,  //空中攻撃中
        Fall,    //攻撃後、着地待ち
        Land,   //着地
    }

    private Phase m_Phase; 

    public PlayerAirAttackState(Player player) : base(player,AnimationState.AirAttack)
    {

    }

    protected override AttackData Data => m_Player.AirAttackData;

    protected override bool IsFinished()
    {
        return m_Player.IsAirAttackFinished();
    }

    public override void Enter()
    {
        m_Phase = Phase.Attack;
        base.Enter();
    }

    public override void Update()
    {
        switch(m_Phase)
        {
            case Phase.Attack:
            base.Update();

                //攻撃中でも着地した場合は、そのまま着地モーションへ
                if(m_Player.IsGrounded)
                {
                    StartLand();
                }
                else if(IsFinished())
                {
                    m_Phase = Phase.Fall;
                }
                break;
            case Phase.Fall:
                //落下中
                if(m_Player.IsGrounded)
                {
                    StartLand();
                }
                break;
            case Phase.Land:
                if(m_Player.IsAnimationFinished(AnimationState.AirAttack_Out))
                {
                    m_Player.ChangeState(m_Player.IdleState);
                }
                break;
        }
    }

    private void StartLand()
    {
        m_Phase = Phase.Land;
        m_Player.RPC_PlayAnimation(AnimationState.AirAttack_Out);
    }
}
