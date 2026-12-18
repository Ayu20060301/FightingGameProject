using System.Collections;
using UnityEngine;

public class ResultCamera : MonoBehaviour
{
    [SerializeField]
    private RoundManager m_RoundManager;
    [SerializeField]
    private FadeController m_Fade;
    [SerializeField]
    private Transform m_Pivot;
    [SerializeField]
    private GameObject m_WinCam;
    [SerializeField]
    private Vector3 m_PivotOffset = new Vector3(0.0f, 1.2f, 0.0f);

    [SerializeField]
    private GameObject m_PlayUI;

    [Header("フェード")]
    [SerializeField]
    private float m_WaitBeforeFade = 1.5f; // KOの余韻を見せる時間
    [SerializeField]
    private float m_FadeTime = 0.5f;

    [Header("寄りの演出")]
    [SerializeField]
    private Vector3 m_StartLocalPos = new Vector3(0.0f, 1.5f, 4.0f); // 斜め前の上から
    [SerializeField]
    private Vector3 m_EndLocalPos = new Vector3(0.0f, 0.1f, 1.5f);   // 正面の目線の高さ
    [SerializeField]
    private float m_DollyTime = 4.0f;
    [SerializeField]
    private AnimationCurve m_Ease = AnimationCurve.EaseInOut(0.0f, 0.0f, 1.0f, 1.0f);
    [SerializeField]
    private AnimationCurve m_HeightEase = AnimationCurve.EaseInOut(0.0f, 0.0f, 1.0f, 1.0f);

    [Header("相手との距離による制限")]
    [SerializeField]
    private float m_MaxDistanceRate = 0.5f; // 相手までの距離に対して、カメラを前に出せる上限の割合
    [SerializeField]
    private float m_MinZ = 1.0f;            // 近づきすぎないための下限


    [SerializeField]
    private float m_CameraYaw = 90.0f; //カメラ正面を0度とした勝者の向き

    [SerializeField]
    private float m_WinnerYaw = 90.0f;

    private Quaternion m_WinnerRotation;

    private Transform m_Winner;
    private Vector3 m_StartPos;
    private Vector3 m_EndPos;
    private float m_Elapsed;
    private Coroutine m_Routine;

    private void OnEnable()
    {
        m_RoundManager.OnRoundStart += HandleRoundStart;
        m_RoundManager.OnMatchEnd += HandleMatchEnd;
    }

    private void OnDisable()
    {
        m_RoundManager.OnRoundStart -= HandleRoundStart;
        m_RoundManager.OnMatchEnd -= HandleMatchEnd;
    }

    private void HandleRoundStart(int round) => Hide();

    private void HandleMatchEnd(int winnerIndex)
    {
        Transform winner = FindPlayer(winnerIndex);
        Transform loser = FindPlayer(1 - winnerIndex);
        if (winner == null || loser == null) return; // 引き分けは通常カメラのまま

        if (m_Routine != null) StopCoroutine(m_Routine);
        m_Routine = StartCoroutine(ResultRoutine(winner, loser));
    }

    private IEnumerator ResultRoutine(Transform winner, Transform loser)
    {
        // KOの余韻を見せてから暗転
        yield return new WaitForSecondsRealtime(m_WaitBeforeFade);
        yield return m_Fade.FadeOut(m_FadeTime);

        // 暗転中にカメラを切り替える
        Show(winner, loser);
        yield return null; // Brainが切り替えを反映するのを1フレーム待つ

        // 明転しながら寄りの演出が始まる
        yield return m_Fade.FadeIn(m_FadeTime);
        m_Routine = null;
    }

    private void Show(Transform winner, Transform loser)
    {

        m_PlayUI.SetActive(false);

        m_Winner = winner;
        m_Elapsed = 0.0f;

        // 相手の位置に関係なく、常に同じ方向から映す
        Quaternion cameraRotation = Quaternion.Euler(0.0f, m_CameraYaw, 0.0f);

        m_StartPos = m_StartLocalPos;
        m_EndPos = m_EndLocalPos;

        m_Pivot.SetPositionAndRotation(winner.position + m_PivotOffset, cameraRotation);

        // 勝者の向きはカメラ基準
        m_WinnerRotation = cameraRotation * Quaternion.Euler(0.0f, m_WinnerYaw, 0.0f);

        m_WinCam.transform.localPosition = m_StartPos;
        m_WinCam.transform.localRotation = Quaternion.Euler(0.0f, 180.0f, 0.0f);
        m_WinCam.SetActive(true);
    }

    private void Hide()
    {
        if (m_Routine != null)
        {
            StopCoroutine(m_Routine);
            m_Routine = null;
        }

        m_Winner = null;
        m_WinCam.SetActive(false);
    }

    // CinemachineBrain(LateUpdate)より前に反映させるためUpdateで処理する
    private void Update()
    {
        if (m_Winner == null) return;

        m_Pivot.position = m_Winner.position + m_PivotOffset;

        // スローモーション中でも一定速度で寄せる
        m_Elapsed += Time.unscaledDeltaTime;
        float rate = Mathf.Clamp01(m_Elapsed / m_DollyTime);

        Vector3 pos = Vector3.Lerp(m_StartPos, m_EndPos, m_Ease.Evaluate(rate));
        pos.y = Mathf.Lerp(m_StartPos.y, m_EndPos.y, m_HeightEase.Evaluate(rate));
        m_WinCam.transform.localPosition = pos;
    }

    private void LateUpdate()
    {
        if (m_Winner == null) return;

        m_Winner.rotation = m_WinnerRotation;
    }

    private static Transform FindPlayer(int index)
    {
        if (index < 0) return null;

        foreach (Player p in FindObjectsByType<Player>(FindObjectsSortMode.None))
        {
            if (p.PlayerIndex == index) return p.transform;
        }
        return null;
    }
}
