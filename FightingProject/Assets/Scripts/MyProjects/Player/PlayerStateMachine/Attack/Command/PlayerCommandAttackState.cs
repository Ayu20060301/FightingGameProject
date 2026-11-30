using UnityEngine;

/// <summary>
/// コマンド技のステート
/// </summary>
public class PlayerCommandAttackState : PlayerState
{
    //アニメ開始直後に、前のクリップの終了判定を拾わないための猶予Tick
    private const int FinishCheckDelayTicks = 2;

    private CommandData m_Command;
    private int m_ELapsedTicks;
    private bool m_IsHasHit;

    public PlayerCommandAttackState(Player player) : base(player)
    {

    }

    public void Setup(CommandData command)
    {
        m_Command = command;
    }

    public override void Enter()
    {
        m_ELapsedTicks = 0;
        m_IsHasHit = false;

        if(m_Command == null)
        {
            m_Player.ChangeState(m_Player.IdleState);
            return;
        }

        m_Player.RPC_PlayAnimation(m_Command.animation);
    }

    public override void Update()
    {
        if (m_Command == null) return;

        AttackData data = m_Command.attack;
        m_ELapsedTicks++;

        //発生～接続の間だけ判定する
        if(!m_IsHasHit && data != null)
        {
            bool isActive =
                m_ELapsedTicks >= data.startupTicks &&
                m_ELapsedTicks < data.startupTicks + data.activeTicks;

            if (isActive)
            {
                m_IsHasHit = m_Player.CheckAttackHit(data);
            }
        }

        //アニメーション終了でIdleへ戻る
        if(m_ELapsedTicks > FinishCheckDelayTicks &&
            m_Player.IsAnimationFinished(m_Command.animation))
        {
            m_Player.ChangeState(m_Player.IdleState);
        }
    }

    public override void Exit()
    {
        m_Command = null;
    }
}
