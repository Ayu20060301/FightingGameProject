using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RoundTextUI : MonoBehaviour
{

    [SerializeField]
    private TMP_Text m_Text;

    [Header("制限時間")]
    [SerializeField]
    private float m_FightTextTime = 1.0f;

    private RoundManager m_RoundManager;
    private RoundManager.RoundPhase m_PrevPhase = (RoundManager.RoundPhase)(-1);
    private float m_HideTimer;

    private void Awake()
    {
        if(m_Text == null)
        {
            m_Text = GetComponent<TMP_Text>();
        }
        m_Text.text = string.Empty;
    }

    private void Update()
    {

    }


    private void OnPhaseChanged(RoundManager.RoundPhase phase)
    {
        m_HideTimer = 0.0f;

        switch(phase)
        {
            case RoundManager.RoundPhase.Ready:
                bool isFinal = m_RoundManager.m_CurrentRound >= m_RoundManager.MaxRounds;
                m_Text.text = isFinal ? "Final Round" : $"Round {m_RoundManager.m_CurrentRound}";
                break;
        }
    }

    private static string GetMatchResultText(int winner)
    {
        switch(winner)
        {
            case 0: return "1P WIN";
            case 1: return "2P WIN";
            default: return "Draw";
        }
    }

    private bool IsTryGetRoundManager()
    {
        if(m_RoundManager == null)
        {
            m_RoundManager = FindFirstObjectByType<RoundManager>();
        }

        return m_RoundManager != null
            && m_RoundManager.Object != null
            && m_RoundManager.Object.IsValid;
    }

}
