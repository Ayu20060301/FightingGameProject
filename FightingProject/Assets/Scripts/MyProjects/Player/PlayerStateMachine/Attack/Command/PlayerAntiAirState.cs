using UnityEngine;

/// <summary>
/// 対空技
/// </summary>
public class PlayerAntiAirState : PlayerCommandAttackState
{

    private enum Phase
    {
        Rise, //上昇～落下中
        Land, //着地
    }

    //着地時に再生するアニメーション
    private const AnimationState LandAnimation = AnimationState.Grounded;

    //着地アニメ開始直後に、前のクリップの終了判定を拾わないための猶予
    private const int LandCheckDelayTicks = 2;

    //地面を離れられなかった場合の保険
    private const int MaxRiseWaitTicks = 10;

    private Phase m_Phase;
    private bool m_IsHasLeftGrounded; //一度でも地面を離れたか
    private int m_LandStartTick;

    public PlayerAntiAirState(Player player) : base(player) { }

    protected override void OnEnter()
    {
        m_Phase = Phase.Rise;
        m_IsHasLeftGrounded = false;

        //m_Player.
    }

    protected override void OnUpdate()
    {
        if (m_Phase != Phase.Rise) return;
    }
}
