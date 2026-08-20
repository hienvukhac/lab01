using UnityEngine;
using System.Collections;

public class CoinEffect : MonoBehaviour
{
    [Header("Cấu hình hiệu ứng")]
    public float moveDistance = 1.5f;   
    public float horizontalOffset = -1f; 
    public float duration = 0.6f;
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Play()
    {
        StartCoroutine(FlyAndFade());
    }

    IEnumerator FlyAndFade()
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + new Vector3(horizontalOffset, moveDistance, 0);
        Color startColor = sr.color;

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = moveCurve.Evaluate(t / duration);

            transform.position = Vector3.Lerp(startPos, endPos, p);

            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, p);
            sr.color = c;

            yield return null;
        }

        Destroy(gameObject);
    }
}