using System;
using UnityEngine;


//エフェクトの種類
public enum EffectType : byte
{
    Hit = 0,
}


[CreateAssetMenu(fileName = "Effect", menuName = "Effect/EffectDatabase")]
public class EffectDatabase : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public EffectType type;
        public ParticleSystem prefab;
        [Min(0)]
        public int prewarmCount = 4;
    }

    public Entry[] entries;

}
