using UnityEngine;

public class VictoryCamera : MonoBehaviour
{
    [SerializeField]
    private RoundManager m_RoundManager;
    [SerializeField]
    private Transform m_Pivot;
    [SerializeField]
    private GameObject m_WinCam;
    [SerializeField]
    private Vector3 m_PivotOffset = new Vector3(0.0f, 1.2f, 0.0f);
    [SerializeField]
    private float m_OrbitSpeed = 12.0f;


    private Transform m_Winner;
    private bool m_IsOrbit;

    private void OnEnable()
    {
        m_RoundManager.OnRoundStart += HandleRoundStart;
        m_RoundManager.OnRoundEnd += HandleRoundEnd;
        m_RoundManager.OnMatchEnd += HandleMatchEnd;
    }


    private void OnDisable()
    {
        m_RoundManager.OnRoundStart -= HandleRoundStart;
        m_RoundManager.OnRoundEnd -= HandleRoundEnd;
        m_RoundManager.OnMatchEnd -= HandleMatchEnd;
    }


    private void HandleRoundStart(int round) => Hide();
    private void HandleRoundEnd(int winner) => Show(winner, false);
    private void HandleMatchEnd(int winner) => Show(winner, true);

    private void Show(int winnerIndex,bool isOrbit)
    {
        m_Winner = FindPlayer(winnerIndex);
        if (m_Winner == null) return;

        m_IsOrbit = isOrbit;

        //勝者の向きに合わせて、正面にカメラが来るように配置
        m_Pivot.SetPositionAndRotation(
            m_Winner.position + m_PivotOffset,
            Quaternion.LookRotation(m_Winner.forward, Vector3.up)
            );

        m_WinCam.SetActive(true);
    }

    private void Hide()
    {
        m_Winner = null;
        m_WinCam.SetActive(false);
    }

    private void LateUpdate()
    {
        if (m_Winner == null) return;

        m_Pivot.position = m_Winner.position + m_PivotOffset;

        if(m_IsOrbit)
        {
            //スローモーション中でも一定速度で回す
            m_Pivot.Rotate(0.0f, m_OrbitSpeed * Time.unscaledDeltaTime, 0.0f, Space.World);
        }
    }


    private static Transform FindPlayer(int index)
    {
        if (index < 0) return null;

        foreach(Player p in FindObjectsByType<Player>(FindObjectsSortMode.None))
        {
            if(p.PlayerIndex == index)
            {
                return p.transform;
            }
        }

        return null;
    }
}
