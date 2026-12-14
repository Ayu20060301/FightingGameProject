using System;
using Fusion;
using UnityEngine;

public class RoundManager : NetworkBehaviour
{
    public enum RoundPhase { Ready,Fighting,RoundEnd,MatchEnd }

    public enum EndReason { None,KO,TimeUp}

    public event Action<int> OnRoundStart; //ラウンド数
    public event Action<int> OnRoundEnd;  //勝者のプレイヤーIndex
    public event Action<int> OnMatchEnd; //勝者Index

    [SerializeField]
    private int m_RoundsToWin = 2;
    [SerializeField]
    private int m_MaxRounds = 3;
    [SerializeField]
    private float m_RoundTime = 99.0f;
    [SerializeField]
    private float m_ReadyTime = 3.0f;
    [SerializeField]
    private float m_RoundEndTime = 3.0f;


    [Networked] 
    public RoundPhase Phase { get; private set; }
    [Networked]
    public EndReason Reason { get; private set; }
    [Networked] 
    public int CurrentRound { get; private set; }
    [Networked] 
    public int LastWinner { get; private set; } = -1;
    [Networked] 
    private TickTimer m_PhaseTimer { get; set; }
    [Networked, Capacity(2)] 
    private NetworkArray<int> m_Wins => default;

    public float RemainingTime => m_PhaseTimer.RemainingTime(Runner) ?? 0.0f;
    public int GetWins(int index) => m_Wins[index];

    private ChangeDetector m_Changes;

    private Player[] m_Players = new Player[2];

    public float RoundTime => m_RoundTime; //制限時間

    public int MaxRounds => m_MaxRounds;
    public int RoundsToWin => m_RoundsToWin;

    public float RoundEndTime => m_RoundEndTime;

    public override void Spawned()
    {
        m_Changes = GetChangeDetector(ChangeDetector.Source.SimulationState);

        if(Object.HasStateAuthority)
        {
            CurrentRound = 1;
            EnterPhase(RoundPhase.Ready, m_ReadyTime);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        if (!FindPlayers()) return;
        
        switch(Phase)
        {
            case RoundPhase.Ready:
                if(m_PhaseTimer.Expired(Runner))
                {
                    EnterPhase(RoundPhase.Fighting, m_RoundTime);
                }
                break;
            case RoundPhase.Fighting:
                UpdateFight();
                break;
            case RoundPhase.RoundEnd:
                if(m_PhaseTimer.Expired(Runner))
                {
                    NextRound();
                }
                break;
        }
    }


    public override void Render()
    {
        foreach(string change in m_Changes.DetectChanges(this))
        {
            if (change != nameof(Phase)) continue;

            switch(Phase)
            {
                case RoundPhase.Ready:    OnRoundStart?.Invoke(CurrentRound); break;
                case RoundPhase.RoundEnd: OnRoundEnd?.Invoke(LastWinner); break;
                case RoundPhase.MatchEnd: OnMatchEnd?.Invoke(LastWinner); break;
            }
        }
    }

    private void UpdateFight()
    {
        bool isKo0 = m_Players[0].IsKO;
        bool isKo1 = m_Players[1].IsKO;

        if(isKo0 || isKo1)
        {
            //相打ちは引き分け
            EndRound(isKo0 && isKo1 ? -1 : (isKo0 ? 1 : 0),EndReason.KO);
        }
        else if(m_PhaseTimer.Expired(Runner))
        {
            EndRound(JudgeByHp(),EndReason.TimeUp);
        }
    }

    private void EndRound(int winner, EndReason reason)
    {
        Reason = reason;
    
        LastWinner = winner;
        if(winner >= 0)
        {
            m_Wins.Set(winner, m_Wins[winner] + 1);
        }

        bool isMatchEnd =
            m_Wins[0] >= m_RoundsToWin ||
            m_Wins[1] >= m_RoundsToWin ||
            CurrentRound >= m_MaxRounds;

        //KOした側のStateを決める
        if(reason == EndReason.KO)
        {
            foreach(Player p in m_Players)
            {
                if(p.IsKO)
                {
                    p.EnterKOState(isMatchEnd);
                }
            }
        }

        if(isMatchEnd)
        {
            //試合の勝者を確定
            LastWinner = m_Wins[0] == m_Wins[1] ? -1 : (m_Wins[0] > m_Wins[1] ? 0 : 1);
        }

        EnterPhase(isMatchEnd ? RoundPhase.MatchEnd : RoundPhase.RoundEnd, m_RoundEndTime);
    }

    private void NextRound()
    {
        CurrentRound++;
        foreach(Player p in m_Players)
        {
            p.ResetForNextRound();
        }

        EnterPhase(RoundPhase.Ready, m_ReadyTime);
    }

    private int JudgeByHp()
    {
        if (m_Players[0].HP == m_Players[1].HP) return -1;
        return m_Players[0].HP > m_Players[1].HP ? 0 : 1;
    }

    private void EnterPhase(RoundPhase phase,float seconds)
    {
        Phase = phase;
        m_PhaseTimer = TickTimer.CreateFromSeconds(Runner, seconds);
    }

    private bool FindPlayers()
    {
        if (m_Players[0] != null && m_Players[1] != null) return true;

        foreach(Player p in FindObjectsByType<Player>(FindObjectsSortMode.None))
        {
            if(p.PlayerIndex is 0 or 1)
            {
                m_Players[p.PlayerIndex] = p;
            }
        }
        return m_Players[0] != null && m_Players[1] != null;
    }
}
