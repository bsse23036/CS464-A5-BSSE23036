using UnityEngine;

public class CoinWaveSpawner : MonoBehaviour
{
    public enum WaveShape { Line, Arc, SCurve }

    [Header("Wave Layout")]
    [SerializeField] private WaveShape shape = WaveShape.Line;
    [SerializeField] private int coinCount = 6;
    [SerializeField] private float spacingZ = 1.2f;
    [SerializeField] private float lateralWidth = 1.6f;
    [SerializeField] private float phaseStep = 0.75f;

    private void Start()
    {
        SpawnWave();
    }

    public void SpawnWave()
    {
        if (CoinPool.Instance == null) return;

        for (int i = 0; i < coinCount; i++)
        {
            float t = (coinCount > 1) ? (float)i / (coinCount - 1) : 0f;
            float zOffset = i * spacingZ;
            float xOffset = 0f;

            if (shape == WaveShape.Arc)
                xOffset = Mathf.Sin(t * Mathf.PI) * lateralWidth;
            else if (shape == WaveShape.SCurve)
                xOffset = Mathf.Sin(t * Mathf.PI * 2f) * (lateralWidth * 0.5f);

            Vector3 worldPos = transform.TransformPoint(new Vector3(xOffset, 0f, zOffset));
            Coin coin = CoinPool.Instance.GetCoin();
            coin.ConfigureWave(worldPos, i * phaseStep);
        }
    }

    public void RespawnWave()
    {
        if (CoinPool.Instance == null) return;
        CoinPool.Instance.ReturnAllCoins();
        SpawnWave();
    }
}