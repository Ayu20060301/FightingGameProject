using UnityEngine;
using System.Collections.Generic;

public enum AnimationState
{
    StanceIdle,  

    Idle,
    Walk,       //歩行
    BackWalk,   //バック移動

    Grounded, //着地

    //===しゃがみ===

    Crouch_In,     //しゃがみに入る状態

    Crouch_Idle,   //しゃがみ状態

    Crouch_Out,   //しゃがみを解除

    //=============

    //===ジャンプ===

    Jump_In,       

    JumpForward_In,
    JumpForward_Out,

    JumpBack_In,
    JumpBack_Out,

    //==============

    //攻撃

    //=============
    //通常攻撃(コンボ攻撃)
    //=============
    NormalAttack,  
    NormalAttack2,  
    NormalAttack3,  
    NormalAttack4,    

    //=============

    LowAttack,      //下攻撃
    
    ForwardAttack,  //前攻撃

    //============
    //空中攻撃
    //============
    AirAttack,    
    
    AirAttack_Out,

    //============

    CrouchAttack, //しゃがみ攻撃


    //===コマンド攻撃===
    AntiAir, //対空
    ChargeAttack, //突進
    AerialAttack,
    GeigekiAttack, //迎撃攻撃
    //==================

    //ダメージを受けた際の各アニメーション
    Hit,            //立ち喰らい
  
    HitDrop_In,
    HitDrop_Place,

    GetUp,
  
    //=====回避=====

    
    Dodge_Forward,
    Dodge_Back,

    //==============


    //ダウン
    Down_In,   
    Down_Loop,

    Death, //死亡

    Win,  //勝利

}

public class PlayerAnimator
{
    //アニメーションのクロスフェード時間
    private const float CrossFadeDuration = 0.05f;

    //Animatorパラメーター
    private static readonly int SpeedParam = Animator.StringToHash("Speed");
 
    private static readonly int IsCrouchParam = Animator.StringToHash("IsCrouch");

    private static Dictionary<AnimationState, string> AnimationNames = new Dictionary<AnimationState, string>
    {
        { AnimationState.StanceIdle,     "StanceIdle"},
        { AnimationState.Idle,           "Idle"},
        { AnimationState.Walk,           "Walk"},
        { AnimationState.BackWalk,       "BackWalk"},
        { AnimationState.Crouch_In,      "Crouch_In"},
        { AnimationState.Crouch_Idle,    "Crouch_Idle"},
        { AnimationState.Crouch_Out,     "Crouch_Out"},
        { AnimationState.Jump_In,        "Jump_In"},
        { AnimationState.Grounded,       "Grounded"},
        { AnimationState.JumpForward_In, "JumpForward_In"},
        { AnimationState.JumpForward_Out,"JumpForward_Out"},
        { AnimationState.JumpBack_In,    "JumpBack_In"},
        { AnimationState.JumpBack_Out,   "JumpBack_Out"},
        { AnimationState.NormalAttack,   "NormalAttack"},
        { AnimationState.NormalAttack2,  "NormalAttack2"},
        { AnimationState.NormalAttack3,  "NormalAttack3"},
        { AnimationState.NormalAttack4,  "NormalAttack4"},
        { AnimationState.LowAttack,      "LowAttack"},
        { AnimationState.ForwardAttack,  "ForwardAttack"},
        { AnimationState.AirAttack,      "AirAttack"},
        { AnimationState.AirAttack_Out,  "AirAttack_Out"},
        { AnimationState.CrouchAttack,   "CrouchAttack"},
        { AnimationState.Hit,            "Hit"},
        { AnimationState.HitDrop_In,     "HitDrop_In"},
        { AnimationState.HitDrop_Place,  "HitDrop_Place"},
        { AnimationState.GetUp,          "GetUp"},
        { AnimationState.Dodge_Forward,  "Dodge_Forward"},
        { AnimationState.Dodge_Back,     "Dodge_Back"},
        { AnimationState.Death,          "Death"},
        { AnimationState.Down_In,        "Down_In"},
        { AnimationState.Down_Loop,      "Down_Loop"},
        { AnimationState.AntiAir,        "AntiAirAttack"},
        { AnimationState.ChargeAttack,   "ChargeAttack"},
        { AnimationState.AerialAttack,   "AerialAttack"},
        { AnimationState.GeigekiAttack,  "GeigekiAttack"},
        {AnimationState.Win,             "Win"},
    };

    private readonly Animator m_Anim;


    public PlayerAnimator(Animator anim)
    {
        m_Anim = anim;
    }

    /// <summary>
    /// アニメーションを再生する
    /// </summary>
    public void Play(AnimationState state)
    {
        if (m_Anim == null) return;

        m_Anim.speed = 1.0f;

        ResetPatameters();
        ApplyParameters(state);


        if(AnimationNames.TryGetValue(state,out string stateName))
        {
            m_Anim.CrossFade(stateName, CrossFadeDuration);
        }
    }

    /// <summary>
    /// 再生速度を変更する
    /// </summary>
    /// <param name="speed"></param>
    public void SetSpeed(float speed)
    {
        if(m_Anim != null)
        {
            m_Anim.speed = speed;
        }
    }

    public bool IsFinished(AnimationState state)
    {
        if (m_Anim == null) return false;

        string stateName = AnimationNames[state];

        //Animatorが遷移中なら終了判定しない
        if (m_Anim.IsInTransition(0))
        {
            LogAnimation($"{stateName} : 遷移中");
            return false;
        }

        AnimatorStateInfo stateInfo = m_Anim.GetCurrentAnimatorStateInfo(0);

        if(!stateInfo.IsName(stateName))
        {
            LogAnimationWarning($"ステート名不一致 : 期待= {stateName},現在のhash = {stateInfo.fullPathHash}");
            return false;
        }


        if(stateInfo.loop)
        {
            LogAnimationWarning($"{stateName} + Loop設定がON");
            return false;
        }


        bool isFinished = stateInfo.normalizedTime >= 1.0f;


        if(isFinished)
        {
            LogAnimation($"{stateName} : 再生終了 normalizedTime = {stateInfo.normalizedTime:F2}");

        }

        return isFinished;
    }

    public float GetNormalizedTime(AnimationState state)
    {
        if (m_Anim == null) return 0.0f;
        if(m_Anim.IsInTransition(0)) return 0.0f;
        if (!AnimationNames.TryGetValue(state, out string stateName)) return 0.0f;


        AnimatorStateInfo stateInfo = m_Anim.GetCurrentAnimatorStateInfo(0);
        if(!stateInfo.IsName(stateName)) return 0.0f;

        return stateInfo.normalizedTime;
    }


    private void ResetPatameters()
    {
        m_Anim.SetFloat(SpeedParam, 1.0f);
        m_Anim.SetBool(IsCrouchParam, false);
    }


    private void ApplyParameters(AnimationState state)
    {
        switch(state)
        {
            case AnimationState.Walk:
            case AnimationState.BackWalk:
                m_Anim.SetFloat(SpeedParam, 2.0f);
                break;
            case AnimationState.Crouch_In:
            case AnimationState.Crouch_Idle:
            case AnimationState.CrouchAttack:
                m_Anim.SetBool(IsCrouchParam, true);
                break;
        }
    }

    //エディタ上のみログ出力
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    private static void LogAnimation(string message) => Debug.Log($"[Animation] {message}");

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    private static void LogAnimationWarning(string message) => Debug.LogWarning($"[Animation] {message}");

}
