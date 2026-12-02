using UnityEngine;

public enum CommandId
{
    None,
    Rush,  //突進
    Intercept, //迎撃
    AntiAir, //対空
}


[CreateAssetMenu(fileName = "Command/コマンド入力", menuName = "Command/CommandData")]
public class CommandData : ScriptableObject
{
    [Tooltip("この技が使うステートの種類")]
    public CommandId id;

    [Tooltip("右向き基準の攻撃入力")]
    public Direction[] sequence;

    [Tooltip("コマンドを成立させるボタン")]
    public AttackButton button;

    [Tooltip("発動時に再生するアニメーション")]
    public AnimationState animation;

    [Tooltip("技の攻撃データ")]
    public AttackData attack;
}
