using UnityEngine;

[RequireComponent(typeof(Light))]
public class BreathingLamp : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 3.5f;
    [SerializeField] private float amplitude = 0.8f;
    [SerializeField] private float speed = 2.2f;
    [SerializeField] private float seed = 14.5f;

    private Light targetLight;

    private void Awake()
    {
        targetLight = GetComponent<Light>();
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        targetLight.intensity = Mathf.Max(0f, baseIntensity + noise * amplitude);
    }
}