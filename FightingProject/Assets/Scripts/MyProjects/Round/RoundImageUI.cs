using UnityEngine;
using UnityEngine.UI;

public class RoundImageUI : MonoBehaviour
{
    [Header("Round N")]
    [SerializeField]
    private GameObject m_RoundGroup;
    [SerializeField]
    private Image m_NumberImage;
    [SerializeField]
    private Sprite[] m_NumberSprite;

    [Header("単体画像")]
    [SerializeField]
    private GameObject m_FinalRound;
    [SerializeField]
    private GameObject m_Fight;
    [SerializeField]
    private GameObject m_KO;
    [SerializeField]
    private GameObject m_TimeUp;
    [SerializeField]
    private GameObject m_P1Win;
    [SerializeField]
    private GameObject m_P2Win; 
    [SerializeField]
    private GameObject m_Draw;

    [Header("表示時間")]
    [SerializeField]
    private float m_FightTime = 1.0f;
    [SerializeField]
    private float m_MatchResultDelay = 1.5f;


    private GameObject[] m_All;
    private float m_HideTimer;
    private float m_ResultTimer;

    private RoundManager m_RoundManager;
    private RoundManager.RoundPhase m_PrevPhase = (RoundManager.RoundPhase)(-1);


    private void Awake()
    {
        m_All = new[]
        {
          m_RoundGroup,m_FinalRound,m_Fight,m_KO,
          m_TimeUp,m_P1Win,m_P2Win,m_Draw
        };

        HideAll();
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
            if (m_HideTimer <= 0.0f) HideAll();
        }

        //試合終了時、KO表示のあとに勝者を表示する
        if (m_ResultTimer > 0.0f)
        {
            m_ResultTimer -= Time.deltaTime;
            if (m_ResultTimer <= 0.0f)
            {
                Show(GetMatchResultObject(m_RoundManager.LastWinner));
            }
        }
    }


    private void OnPhaseChanged(RoundManager.RoundPhase phase)
    {
        //前のフェーズのタイマーを残さない
        m_HideTimer = 0.0f;
        m_ResultTimer = 0.0f;

        switch (phase)
        {
            case RoundManager.RoundPhase.Ready:
                ShowRound(m_RoundManager.CurrentRound, m_RoundManager.MaxRounds);
                break;

            case RoundManager.RoundPhase.Fighting:
                Show(m_Fight);
                m_HideTimer = m_FightTime;
                break;

            case RoundManager.RoundPhase.RoundEnd:
                Show(GetReasonObject());
                break;

            case RoundManager.RoundPhase.MatchEnd:
                Show(GetReasonObject());
                m_ResultTimer = m_MatchResultDelay;
                break;
        }

    }

    private void ShowRound(int round,int maxRounds)
    {
        if(round >= maxRounds)
        {
            Show(m_FinalRound);
            return;
        }

        //数字のスプライトを差し替える
        int index = Mathf.Clamp(round - 1, 0, m_NumberSprite.Length - 1);
        m_NumberImage.sprite = m_NumberSprite[index];
        m_NumberImage.SetNativeSize();  //数字ごとに画像サイズが違う場合に備える

        Show(m_RoundGroup);
    }

    private GameObject GetReasonObject()
    {
        return m_RoundManager.Reason == RoundManager.EndReason.TimeUp ? m_TimeUp : m_KO;
    }

    private GameObject GetMatchResultObject(int winner)
    {
        switch (winner)
        {
            case 0:    return m_P1Win;
            case 1:    return m_P2Win;
            default:   return m_Draw;
        }
    }
    private void Show(GameObject target)
    {
        HideAll();
        if(target != null)
        {
            target.SetActive(true);
        }
    }

    private void HideAll()
    {
        foreach(GameObject obj in m_All)
        {
            if(obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    private bool IsTryGetRoundManager()
    {
        if ((m_RoundManager))
        {
            m_RoundManager = FindFirstObjectByType<RoundManager>();
        }

        return m_RoundManager != null
            && m_RoundManager.Object != null
            && m_RoundManager.Object.IsValid;
    }

}
