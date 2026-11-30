using UnityEngine;



[CreateAssetMenu(fileName = "Command/コマンド入力", menuName = "Command/CommandData")]
public class CommandData : ScriptableObject
{
    [Tooltip("右向き基準の攻撃入力")]
    public Direction[] sequence;

    [Tooltip("コマンドを成立させるボタン")]
    public AttackButton button;

    [Tooltip("発動時に再生するアニメーション")]
    public AnimationState animation;

    [Tooltip("技の攻撃データ")]
    public AttackData attack;
}
