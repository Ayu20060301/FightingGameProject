using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EffectManager : SingletonMonoBehaviour<EffectManager>
{
    [SerializeField]
    private EffectDatabase database;

    private readonly Dictionary<EffectType, ParticleSystem> prefabs = new();

    private readonly Dictionary<EffectType, Stack<ParticleSystem>> pools = new();

    private readonly List<(EffectType type, ParticleSystem ps)> active = new();

    protected override void Awake()
    {
        foreach(var entry in database.entries)
        {
            if (entry.prefab == null) continue;

            prefabs[entry.type] = entry.prefab;
            var pool = new Stack<ParticleSystem>();
            pools[entry.type] = pool;

            for(int i= 0; i < entry.prewarmCount; i++)
            {
                pool.Push(Create(entry.prefab));
            }
        }
    }

    public void Play(EffectType type,Vector3 position,Quaternion rotation)
    {
        if(!pools.TryGetValue(type,out var pool))
        {
            Debug.LogWarning($"Effect未登録: {type}");
            return;
        }

        var ps = pool.Count > 0 ? pool.Pop() : Create(prefabs[type]);
        ps.transform.SetPositionAndRotation(position, rotation);
        ps.gameObject.SetActive(true);
        ps.Play(true);
        active.Add((type, ps));
    }


    public void StopAll()
    {
        for(int i = active.Count - 1; i >= 0; i--)
        {
            Release(i);
        }
    }

    private void Update()
    {
        for(int i = active.Count - 1; i >= 0; i--)
        {
            if (!active[i].ps.IsAlive(true))
            {
                Release(i);
            }
        }
    }

    private ParticleSystem Create(ParticleSystem prefab)
    {
        var ps = Instantiate(prefab, transform);
        ps.gameObject.SetActive(false);
        return ps;
    }


    private void Release(int index)
    {
        var (type, ps) = active[index];
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.gameObject.SetActive(false);
        pools[type].Push(ps);
        active.RemoveAt(index);
    }

}
