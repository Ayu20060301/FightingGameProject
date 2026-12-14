using System.Collections;
using UnityEngine;

public class FadeController : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup m_CanvasGroup;
    [SerializeField]
    private float m_DefaultDuration = 0.5f;


    private void Reset()
    {
        m_CanvasGroup = GetComponent<CanvasGroup>();
    }

    public IEnumerator FadeOut(float duration = -1.0f)
    {
        yield return Fade(1.0f, duration);
    }

    public IEnumerator FadeIn(float duration = -1.0f)
    {
        yield return Fade(0.0f, duration);
    }

    private IEnumerator Fade(float targetAlpha,float duration)
    {
        if(duration < 0.0f)
        {
            duration = m_DefaultDuration;
        }

        m_CanvasGroup.blocksRaycasts = true; //フェード中は入力を遮断
        float start = m_CanvasGroup.alpha;
        float time = 0.0f;

        while(time < duration)
        {
            time += Time.unscaledDeltaTime;
            m_CanvasGroup.alpha = Mathf.Lerp(start, targetAlpha, time / duration);
            yield return null;
        }


        m_CanvasGroup.alpha = targetAlpha;
        m_CanvasGroup.blocksRaycasts = targetAlpha > 0.0f;
    }

}
