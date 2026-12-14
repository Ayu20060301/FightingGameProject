using UnityEngine;
using UnityEngine.UI;

public class WinMarkerUI : MonoBehaviour
{
    [Header("対象")]
    [SerializeField]
    private int m_PlayerIndex;

    [Header("マーカー(勝利数分)")]
    [SerializeField]
    private Image[] m_Markers;

    [Header("表示")]
    [SerializeField]
    private Color m_OffColor = new Color(0.25f, 0.25f, 0.25f, 1.0f);
    [SerializeField]
    private Color m_OnColor = new Color(1.0f, 1.0f, 1.0f);

    [Header("点灯するタイミング")]
    [SerializeField]
    private float m_LightDelay = 1.5f; //KOしてから点灯するまでの時間

    private RoundManager m_RoundManager;

    private int m_TargetWins; //RoundManagerの現在の勝ち数

    private float m_DelayTimer; //点灯までの待ち時間

    private int m_PrevWins = -1;

    private void Awake()
    {
        Refresh(0);
    }


    private void Update()
    {
        if (!IsTryGetroundManager()) return;

        int wins = m_RoundManager.GetWins(m_PlayerIndex);
        
        //勝ち数が変わった時
        if(wins != m_TargetWins)
        {
            bool isIncreased = wins > m_TargetWins;
            m_TargetWins = wins;

            if(isIncreased)
            {
                m_DelayTimer = m_LightDelay;
            }
            else
            {
                m_DelayTimer = 0.0f;
                Refresh(wins);
            }
        }

        //待ち時間が終わったら点灯
        if(m_DelayTimer > 0.0f)
        {
            m_DelayTimer -= Time.deltaTime;
            if(m_DelayTimer <= 0.0f)
            {
                Refresh(m_TargetWins);
            }
        }
    }

    /// <summary>
    /// 勝ち分だけマーカーを点灯させる
    /// </summary>
    private void Refresh(int wins)
    {
        for(int i = 0; i < m_Markers.Length; i++)
        {
            m_Markers[i].color = i < wins ? m_OnColor : m_OffColor;
        }
    }

    private bool IsTryGetroundManager()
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
