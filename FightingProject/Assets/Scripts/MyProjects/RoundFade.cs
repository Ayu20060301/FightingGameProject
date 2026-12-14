using System.Collections;
using UnityEngine;

public class RoundFade : MonoBehaviour
{
    [SerializeField]
    private RoundManager m_RoundManager;
    [SerializeField]
    private FadeController m_FadeController;
    [SerializeField]
    private float m_FadeTime = 0.4f;


    private Coroutine m_Routine;


    private void OnEnable()
    {
        m_RoundManager.OnRoundStart += HandleRoundStart; 
        m_RoundManager.OnRoundEnd += HandleRoundEnd; 
    }

    private void OnDisable()
    {
        m_RoundManager.OnRoundStart -= HandleRoundStart;
        m_RoundManager.OnRoundEnd -= HandleRoundEnd;
    }


    private void HandleRoundStart(int round)
    {
        Play(FadeInRoutine());
    }

    private void HandleRoundEnd(int winner)
    {
        Play(FadeOutRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        yield return m_FadeController.FadeIn(m_FadeTime);
    }

    private IEnumerator FadeOutRoutine()
    {
        float wait = Mathf.Max(0.0f, m_RoundManager.RoundEndTime - m_FadeTime - 0.1f);
        yield return new WaitForSecondsRealtime(wait);
        yield return m_FadeController.FadeOut(m_FadeTime);
    }

    private void Play(IEnumerator routine)
    {
        if ((m_Routine != null))
        {
            StopCoroutine(m_Routine);
        }
        m_Routine = StartCoroutine(routine);
    }
}
