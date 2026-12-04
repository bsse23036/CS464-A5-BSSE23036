using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotateSpeed = 120f;

    [Header("Arithmetic Sine-Wave Bobbing")]
    public bool enableBobbing = true;
    public float bobSpeed = 2.6f;
    public float bobHeight = 0.22f;
    public float bobPhase = 0f;

    [Header("Audio & Visual Feedback")]
    [SerializeField] private GameObject pickupEffectPrefab;

    private Vector3 startPosition;
    private bool isCollected = false;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void OnEnable()
    {
        isCollected = false;
        startPosition = transform.position;
    }

    public void ConfigureWave(Vector3 worldPosition, float phaseRadians)
    {
        transform.position = worldPosition;
        startPosition = worldPosition;
        bobPhase = phaseRadians;
        isCollected = false;
    }

    private void Update()
    {
        // 1. Continuous rotation around the world Y-axis
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

        // 2. Arithmetic sine wave: y(t) = y0 + A * sin(omega * t + phi)
        if (enableBobbing)
        {
            float newY = startPosition.y + Mathf.Sin((Time.time * bobSpeed) + bobPhase) * bobHeight;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player") || (other.transform.parent != null && other.transform.parent.CompareTag("Player")))
        {
            isCollected = true;

            if (GameManager.Instance != null)
                GameManager.Instance.AddCoin();

            if (SfxPlayer.Instance != null)
                SfxPlayer.Instance.PlayPickup();

            if (pickupEffectPrefab != null)
                Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);

            gameObject.SetActive(false);
        }
    }
}