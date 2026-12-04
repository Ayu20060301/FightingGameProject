
/// <summary>
/// 対空技: 上昇しながら攻撃 → 着地したら着地アニメ → Idle
/// </summary>
public class PlayerAntiAirState : PlayerAttackState
{

    private enum Phase
    {
        Rising,
        Landing,
    }


    private const float LaunchHeight = 1.0f; //上昇する高さ
    private const int MinRiseTicks = 3;    //離陸直後の接地判定を無視するTick数 

    private const AnimationState AttackAnimation = AnimationState.AntiAir;
    private const AnimationState LandAnimation = AnimationState.Grounded;

    private Phase m_Phase;

    public PlayerAntiAirState(Player player) : base(player)
    {

    }

    //着地中は判定を出さない
    protected override AttackData Data =>
      m_Phase == Phase.Rising ? m_Player.AntiAirAttackData : null;

    //着地アニメが終わったら終了 → 基底がIdleへ遷移
    protected override bool IsFinished()
    {
        return m_Phase == Phase.Landing && m_Player.IsAnimationFinished(LandAnimation);
    }

    public override void Enter()
    {
        m_Phase = Phase.Rising;
        BeginAttack(AttackAnimation);
        m_Player.Launch(LaunchHeight);
    }

    public override void Update()
    {
        if (m_Phase == Phase.Rising && ElapsedTicks >= MinRiseTicks && m_Player.IsGrounded)
        {
            EnterLanding();
        }

        //判定更新 + 終了判定
        base.Update();
    }

    /// <summary>
    /// 着地フェーズへ変更
    /// </summary>
    private void EnterLanding()
    {
        m_Phase = Phase.Landing;

        //着地アニメーション開始
        BeginAttack(LandAnimation);
    }
}
