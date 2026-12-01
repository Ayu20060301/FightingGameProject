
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

    //倒れたまま待つ時間(秒)。
    private const float WaitDuration = 1.0f;

    private Phase m_Phase;

    private float m_WaitTimer;

    private bool m_IsHasLeftGround; //一度でも地面から離れたか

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
                //接地したら着地モーションへ
                if(!m_Player.IsGrounded)
                {
                    m_IsHasLeftGround = true;
                }
                else if(m_IsHasLeftGround)
                {
                    m_Phase = Phase.Place;
                    m_Player.RPC_PlayAnimation(AnimationState.HitDrop_Place);
                }
                break;
            case Phase.Place:
                //着地モーションが終わったら起き上がりへ
                if(m_Player.IsAnimationFinished(AnimationState.HitDrop_Place))
                {
                    m_Phase = Phase.Wait;
                    m_WaitTimer = WaitDuration;
                }
                break;
            case Phase.Wait:
                //最後のポーズのまま倒れて待つ
                m_WaitTimer -= m_Player.Runner.DeltaTime;
                if(m_WaitTimer <= 0.0f)
                {
                    m_Phase = Phase.GetUp;
                    m_Player.RPC_PlayAnimation(AnimationState.GetUp);
                }
                break;
            case Phase.GetUp:
                    //起き上がりが終わったらIdleへ
                    if (m_Player.IsAnimationFinished(AnimationState.GetUp))
                    {
                        m_Player.ChangeState(m_Player.IdleState);
                    }
                    break;
                }
    }
}
