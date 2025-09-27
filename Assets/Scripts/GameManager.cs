using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("CoinFlyer")]
    public UICoinFly CoinFlyer;
    [Header("Customer")]
    public GameObject customerPrefab;
    [Header("UI")]
    public TextMeshProUGUI scoreText;

    private int score = 0;

    
    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    void Start()
    {
        UpdateScoreUI();
        SpawnCustomer();
    }

    public void AddScore(int v)
    {
        score += v;
            UpdateScoreUI();
        // spawn coins UI animation
        CoinFlyer.SpawnCoins(customerPrefab.transform.position,10);
    }

    void UpdateScoreUI() => scoreText.text = $"{score}";

    public void SpawnCustomer()
    {
      customerPrefab.GetComponent<MeshRenderer>().enabled = true;
    }
}
