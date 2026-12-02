
/// <summary>
/// コマンド技ステートの基底クラス。技固有の処理は OnEnter / OnUpdate / OnExit に書く
/// </summary>
public abstract class PlayerCommandAttackState : PlayerAttackState
{
    //アニメ開始直後に、前のクリップの終了判定を拾わないための猶予Tick
    private const int FinishCheckDelayTicks = 2;

    protected CommandData m_Command;

    protected PlayerCommandAttackState(Player player) : base(player) { }

    protected override AttackData Data => m_Command != null ? m_Command.attack : null;

    protected override bool IsFinished()
    {
        return m_Command != null &&
               ElapsedTicks > FinishCheckDelayTicks &&
               m_Player.IsAnimationFinished(m_Command.animation);
    }

    public void Setup(CommandData command)
    {
        m_Command = command;
    }

    public override void Enter()
    {
        if (m_Command == null)
        {
            m_Player.ChangeState(m_Player.IdleState);
            return;
        }

        //基底のEnterは固定アニメを再生するので呼ばず、BeginAttackで再生する
        BeginAttack(m_Command.animation);
        OnEnter();
    }

    public override void Update()
    {
        if (m_Command == null) return;

        UpdateHit();
        OnUpdate();

        //OnUpdate内でStateが変わった場合は終了判定をしない
        if (m_Player.CurrentState != this) return;

        IsTryChangeState(IsFinished(), m_Player.IdleState);
    }

    public override void Exit()
    {
        OnExit();
        m_Command = null;
    }

    protected virtual void OnEnter() { }
    protected virtual void OnUpdate() { }
    protected virtual void OnExit() { }
}
