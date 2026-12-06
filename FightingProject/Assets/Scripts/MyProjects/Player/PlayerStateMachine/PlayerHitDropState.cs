
//ヒットドロップ
public class PlayerHitDropState : PlayerState
{

    private enum Phase
    {
        Drop,  //ヒットドロップ中。地面につくまで
        Place, //着地モーション
        Wait,  //倒れたまま少し待つ
        GetUp, //起き上がり
    }

    //ダウンしている時間(秒)。
    private const float WaitDuration = 0.5f;

    private Phase m_Phase;

    private float m_WaitTimer;

    private bool m_IsHasLeftGround; //一度でも地面から離れたか

    /// <summary>
    /// ダウン中は攻撃を受けない
    /// </summary>
    public bool IsInvincible => true;

    public PlayerHitDropState(Player player) : base(player)
    {

    }

    public override void Enter()
    {
        m_Phase = Phase.Drop;
        m_WaitTimer = 0.0f;
        m_IsHasLeftGround = !m_Player.IsGrounded;
        m_Player.RPC_PlayAnimation(AnimationState.HitDrop_In);
    }

    public override void Update()
    {
        switch(m_Phase)
        {
            case Phase.Drop:
                UpdateDrop();
                break;
            case Phase.Place:
                UpdatePlace();
                break;
            case Phase.Wait:
                UpdateWait();
                break;
            case Phase.GetUp:
                UpdateGetUp();
                    break;
                }
    }

    /// <summary>
    /// 落下中
    /// </summary>
    private void UpdateDrop()
    {
        if(!m_Player.IsGrounded)
        {
            m_IsHasLeftGround = true;
            return;
        }

        //一度空中に出てから接地した場合
        if(m_IsHasLeftGround)
        {
            ChangePhase(Phase.Place, AnimationState.HitDrop_Place);
        }
    }

    /// <summary>
    /// 着地アニメーション
    /// </summary>
    private void UpdatePlace()
    {
        if (!m_Player.IsAnimationFinished(AnimationState.HitDrop_Place)) return;

        m_Phase = Phase.Wait;
        m_WaitTimer = WaitDuration;
    }

    /// <summary>
    /// ダウン中
    /// </summary>
    private void UpdateWait()
    {

        //KOしている場合は、倒れたまま起き上がらない
        if (m_Player.IsKO) return;

        m_WaitTimer -= m_Player.Runner.DeltaTime;

        if (m_WaitTimer > 0.0f) return;

        ChangePhase(Phase.GetUp, AnimationState.GetUp);
    }

    /// <summary>
    /// 起き上がり
    /// </summary>
    private void UpdateGetUp()
    {
        if (!m_Player.IsAnimationFinished(AnimationState.GetUp)) return;

        m_Player.ChangeState(m_Player.IdleState);
    }

    /// <summary>
    /// フェーズとアニメーションを変更
    /// </summary>
    /// <param name="nextPhase"></param>
    /// <param name="animation"></param>
    private void ChangePhase(Phase nextPhase,AnimationState animation)
    {
        m_Phase = nextPhase;
        m_Player.RPC_PlayAnimation(animation);
    }

}
