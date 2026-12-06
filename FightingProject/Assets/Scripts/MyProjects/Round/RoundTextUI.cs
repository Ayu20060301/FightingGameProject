using TMPro;
using UnityEngine;

public class RoundTextUI : MonoBehaviour
{

    [SerializeField]
    private TMP_Text m_Text;

    [Header("制限時間")]
    [SerializeField]
    private float m_FightTextTime = 1.0f;
    [SerializeField]
    private float m_MatchResultDelay = 1.5f;

    private float m_HideTimer;
    private float m_ResultTimer;

    private RoundManager m_RoundManager;
    private RoundManager.RoundPhase m_PrevPhase = (RoundManager.RoundPhase)(-1);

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

        if (!IsTryGetRoundManager()) return;

        RoundManager.RoundPhase phase = m_RoundManager.Phase;

        //Phaseが変わった瞬間だけ表示を切り替える
        if (phase != m_PrevPhase)
        {
            m_PrevPhase = phase;
            OnPhaseChanged(phase);
        }

        //FIGHT!を一定時間で消す
        if (m_HideTimer > 0.0f)
        {
            m_HideTimer -= Time.deltaTime;
            if (m_HideTimer <= 0.0f) m_Text.text = string.Empty;
        }

        //試合終了時、KO表示のあとに商社を表示する
        if(m_ResultTimer > 0.0f)
        {
            m_ResultTimer -= Time.deltaTime;
            if(m_ResultTimer <= 0.0f)
            {
                m_Text.text = GetMatchResultText(m_RoundManager.LastWinner);
            }
        }
    }

    private void OnPhaseChanged(RoundManager.RoundPhase phase)
    {
        m_HideTimer = 0.0f;

        switch(phase)
        {
            case RoundManager.RoundPhase.Ready:
                bool isFinal = m_RoundManager.CurrentRound >= m_RoundManager.MaxRounds;
                m_Text.text = isFinal ? "Final Round" : $"Round {m_RoundManager.CurrentRound}";
                break;
            case RoundManager.RoundPhase.Fighting:
                m_Text.text = "Fight!";
                m_HideTimer = m_FightTextTime;
                break;

            case RoundManager.RoundPhase.RoundEnd:
                m_Text.text = GetReasonText();
                break;

            case RoundManager.RoundPhase.MatchEnd:
                m_Text.text = GetReasonText();
                m_ResultTimer = m_MatchResultDelay;
                break;
        }
    }

    private string GetReasonText()
    {
        return m_RoundManager.Reason == RoundManager.EndReason.TimeUp ? "Time Up" : "KO!";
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
