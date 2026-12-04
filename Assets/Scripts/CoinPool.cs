using System.Collections.Generic;
using UnityEngine;

public class CoinPool : MonoBehaviour
{
    public static CoinPool Instance { get; private set; }

    [Header("Pool Configuration")]
    [SerializeField] private Coin coinPrefab;
    [SerializeField] private int initialPoolSize = 12;

    private readonly List<Coin> pool = new List<Coin>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        PrewarmPool();
    }

    private void PrewarmPool()
    {
        if (coinPrefab == null) return;

        for (int i = 0; i < initialPoolSize; i++)
        {
            Coin coin = Instantiate(coinPrefab, transform);
            coin.gameObject.SetActive(false);
            pool.Add(coin);
        }
    }

    public Coin GetCoin()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].gameObject.activeInHierarchy)
            {
                pool[i].gameObject.SetActive(true);
                return pool[i];
            }
        }

        // Expand only if all prewarmed coins are currently active
        Coin extra = Instantiate(coinPrefab, transform);
        pool.Add(extra);
        return extra;
    }

    public void ReturnAllCoins()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i].gameObject.activeInHierarchy)
                pool[i].gameObject.SetActive(false);
        }
    }
}