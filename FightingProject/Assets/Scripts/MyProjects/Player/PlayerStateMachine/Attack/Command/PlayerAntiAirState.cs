
/// <summary>
/// 対空技: 上昇しながら攻撃 → 着地したら着地アニメ → Idle
/// </summary>
public class PlayerAntiAirState : PlayerCommandAttackState
{
    private enum Phase
    {
        Rise, //上昇～落下中
        Land, //着地アニメ
    }

    //着地時に再生するアニメーション
    private const AnimationState LandAnimation = AnimationState.Grounded;

    //着地アニメ開始直後に、前のクリップの終了判定を拾わないための猶予Tick
    private const int LandCheckDelayTicks = 2;

    //地面を離れられなかった場合の保険(Tick)
    private const int MaxRiseWaitTicks = 10;

    private Phase m_Phase;
    private bool m_HasLeftGround;   //一度でも地面を離れたか
    private int m_LandStartTick;

    public PlayerAntiAirState(Player player) : base(player) { }

    protected override void OnEnter()
    {
        m_Phase = Phase.Rise;
        m_HasLeftGround = false;
    }

    protected override void OnUpdate()
    {
        if (m_Phase != Phase.Rise) return;

        //空中にいる間は着地待ち
        if (!m_Player.IsGrounded)
        {
            m_HasLeftGround = true;
            return;
        }

        //Enter直後はまだ接地扱いなので、一度離れるまで着地とみなさない
        bool isLanded = m_HasLeftGround || ElapsedTicks > MaxRiseWaitTicks;
        if (!isLanded) return;

        m_Phase = Phase.Land;
        m_LandStartTick = m_Player.Runner.Tick;
        m_Player.RPC_PlayAnimation(LandAnimation);
    }

    //着地アニメが終わったらIdleへ(上昇中はアニメが終わっても戻らない)
    protected override bool IsFinished()
    {
        if (m_Phase != Phase.Land) return false;

        return m_Player.Runner.Tick - m_LandStartTick > LandCheckDelayTicks &&
               m_Player.IsAnimationFinished(LandAnimation);
    }
}