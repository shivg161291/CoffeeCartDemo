using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UICoinFly : MonoBehaviour
{
    public static UICoinFly Instance;

    public RectTransform coinPrefab;   // Assign coin prefab (UI Image)
    public RectTransform targetUI;     // Assign UI coin icon
    public Canvas canvas;              // Your UI canvas

    [Header("Animation Settings")]
    public float scatterRadius = 80f;   // how far coins scatter
    public float scatterDuration = 0.3f;
    public float flyDuration = 0.7f;
    public int coinCount = 6;

    void Awake()
    {
        Instance = this;
    }

    public void SpawnCoins(Vector3 worldPos, int count = -1)
    {
        if (count <= 0) count = coinCount;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        for (int i = 0; i < count; i++)
        {
            RectTransform coin = Instantiate(coinPrefab, canvas.transform);
            coin.position = screenPos;

            // random scatter offset
            Vector3 scatterOffset = new Vector3(
                Random.Range(-scatterRadius, scatterRadius),
                Random.Range(-scatterRadius, scatterRadius),
                0
            );

            StartCoroutine(AnimateCoin(coin, screenPos, scatterOffset));
        }
    }

    IEnumerator AnimateCoin(RectTransform coin, Vector3 startPos, Vector3 scatterOffset)
    {
        // Step 1: Scatter outward
        float t = 0;
        Vector3 scatterPos = startPos + scatterOffset;
        while (t < 1)
        {
            t += Time.deltaTime / scatterDuration;
            coin.position = Vector3.Lerp(startPos, scatterPos, t);
            yield return null;
        }

        // Step 2: Small delay before flying
        yield return new WaitForSeconds(Random.Range(0.1f, 0.2f));

        // Step 3: Fly to target
        t = 0;
        Vector3 targetPos = targetUI.position;
        while (t < 1)
        {
            t += Time.deltaTime / flyDuration;
            // add curve for smooth feel
            float curve = Mathf.SmoothStep(0, 1, t);
            coin.position = Vector3.Lerp(scatterPos, targetPos, curve);
            yield return null;
        }

        Destroy(coin.gameObject);
    }
}
