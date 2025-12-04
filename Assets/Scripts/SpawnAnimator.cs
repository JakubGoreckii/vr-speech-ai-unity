using UnityEngine;
using System.Collections;

public class SpawnAnimator : MonoBehaviour
{
    public Vector3 finalPosition = new Vector3(0f, 3f, 0f);
    public float riseHeight = 2f;
    public float duration = 1.0f;

    private Quaternion originalRotation;

    public void Play()
    {
        originalRotation = transform.rotation;
        StartCoroutine(AnimationRoutine());
    }

    IEnumerator AnimationRoutine()
    {
        Vector3 startPos = finalPosition + Vector3.down * riseHeight;
        Vector3 endPos = finalPosition;

        transform.position = startPos;
        transform.rotation = originalRotation;

        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;

            transform.position = Vector3.Lerp(startPos, endPos, t);

            transform.rotation = originalRotation * Quaternion.Euler(0f, 0f, t * 360f);

            time += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;
        transform.rotation = originalRotation * Quaternion.Euler(0f, 0f, 360f);
    }
}
