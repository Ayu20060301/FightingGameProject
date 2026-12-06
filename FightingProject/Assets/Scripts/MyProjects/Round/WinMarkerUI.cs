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

    private RoundManager m_RoundManager;
    private int m_PrevWins = -1;

    private void Awake()
    {
        Refresh(0);
    }


    private void Update()
    {
        if (!IsTryGetroundManager()) return;

        int wins = m_RoundManager.GetWins(m_PlayerIndex);

        //勝ち数が変わった時だけ更新する
        if (wins == m_PrevWins) return;

        m_PrevWins = wins;
        Refresh(wins);
    }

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
