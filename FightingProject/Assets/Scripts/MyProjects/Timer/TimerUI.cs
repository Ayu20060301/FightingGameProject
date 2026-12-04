using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text m_Text;
    [SerializeField]
    private Color m_NormalColor = Color.white;
    [SerializeField]
    private Color m_LowColor = Color.red;
    [SerializeField]
    private float m_LowTimeThreshold = 10.0f;

    private RoundManager m_RoundManager;
    private float m_DisplayTime;

    // Update is called once per frame
    void Update()
    {

        if (!IsTryGetRoundManager()) return;
       
        switch(m_RoundManager.m_Phase)
        {
            case RoundManager.RoundPhase.Ready:
                m_DisplayTime = m_RoundManager.RoundTime;
                break;
            case RoundManager.RoundPhase.Fighting:
                m_DisplayTime = m_RoundManager.RemainingTime;
                break;
        }

        m_Text.text = Mathf.CeilToInt(m_DisplayTime).ToString("00");
        m_Text.color = m_DisplayTime <= m_LowTimeThreshold ? m_LowColor : m_NormalColor;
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
