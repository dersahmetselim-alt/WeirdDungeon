using System.Collections;
using UnityEngine;

public class LootBounce : MonoBehaviour
{
    [Header("Bouncing Params")]
    [Tooltip("Peak height of the bounce")]
    [SerializeField] float bounceHeight = .6f;

    [Tooltip("Bounce's total duration")]
    [SerializeField] float duration = .35f;

    private void Start()
    {
        StartCoroutine(BounceRoutine());
    }

    IEnumerator BounceRoutine()
    {
        var startPos = transform.position;

        var targetPos = startPos + new Vector3(Random.Range(-.4f, -.4f), Random.Range(-.2f, -.2f), 0f);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float height = Mathf.Sin(t * Mathf.PI) * bounceHeight;
            transform.position = Vector3.Lerp(startPos, targetPos, t) + Vector3.up * height;

            yield return null;
        }
        transform.position = targetPos;
    }
}
