


public class PlayerIdleState : PlayerState
{

    public PlayerIdleState(Player player) : base(player)
    {

    }


    public override void Enter()
    {
        m_Player.RPC_PlayAnimation(AnimationState.Idle);
    }

    public override void Update()
    {
        InputState input = m_Player.Input;


        //ジャンプ入力バッファ
        if (m_Player.IsJumpRequested && m_Player.IsCanJump)
        {
            m_Player.ChangeState(m_Player.JumpState);
            return;
        }


        if (m_Player.IsDodgePressed && m_Player.IsGrounded)
        {
            m_Player.ChangeState(m_Player.DodgeState);
            return;
        }


        if (IsTryCommandAttack()) return;

        //上にあるほど優先度が高い
        if (IsTryChangeState(input.Direction.IsHorizontal(), m_Player.WalkState) ||    //左右移動
            IsTryChangeState(input.Direction.IsDown(), m_Player.CrouchIdleState) ||  //しゃがみ
            IsTryChangeState(input.IsNormalAttack,m_Player.NormalAttackState) ||
            IsTryChangeState(input.IsLowAttack,m_Player.LowAttackState) ||
            IsTryChangeState(input.IsForwardAttack,m_Player.ForwardAttackState))
        {
            return;
        }
    }
}
