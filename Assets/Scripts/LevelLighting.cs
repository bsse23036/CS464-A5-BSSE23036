using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class LevelLighting : MonoBehaviour
{
    [System.Serializable]
    public struct SceneLook
    {
        public string moodName;
        public Color sunColor;
        public float sunIntensity;
        public Vector3 sunEulerAngles;
        public Color ambientColor;
        public Color fogColor;
        [Range(0f, 0.05f)] public float fogDensity;
    }

    [Header("References")]
    [SerializeField] private Light directionalSun;

    [Header("Row 0 = MainMenu, Rows 1-5 = Levels 1-5")]
    [SerializeField] private SceneLook[] looks = new SceneLook[]
    {
        // Row 0: MainMenu (flat and bright)
        new SceneLook
        {
            moodName = "Menu",
            sunColor = new Color(1f, 1f, 1f),
            sunIntensity = 0.60f,
            sunEulerAngles = new Vector3(50f, -30f, 0f),
            ambientColor = new Color(0.29f, 0.33f, 0.41f), // #4A5568
            fogColor = new Color(0.29f, 0.33f, 0.41f),
            fogDensity = 0f
        },
        // Row 1: Level 1 - Crisp Morning
        new SceneLook
        {
            moodName = "Morning",
            sunColor = new Color(1.00f, 0.92f, 0.80f),      // #FFEBC8
            sunIntensity = 1.12f,
            sunEulerAngles = new Vector3(28f, 35f, 0f),
            ambientColor = new Color(0.43f, 0.53f, 0.66f),  // #6E87A8
            fogColor = new Color(0.62f, 0.68f, 0.76f),      // #9EADC2
            fogDensity = 0.002f
        },
        // Row 2: Level 2 - Golden Late Afternoon
        new SceneLook
        {
            moodName = "Late Afternoon",
            sunColor = new Color(1.00f, 0.74f, 0.45f),      // #FFBD73
            sunIntensity = 0.94f,
            sunEulerAngles = new Vector3(16f, -45f, 0f),
            ambientColor = new Color(0.36f, 0.41f, 0.54f),  // #5C698A
            fogColor = new Color(0.76f, 0.70f, 0.60f),      // #C2B399
            fogDensity = 0.005f
        },
        // Row 3: Level 3 - Ember Night
        new SceneLook
        {
            moodName = "Night Fire",
            sunColor = new Color(0.28f, 0.35f, 0.48f),      // #47597A
            sunIntensity = 0.28f,
            sunEulerAngles = new Vector3(65f, 120f, 0f),
            ambientColor = new Color(0.14f, 0.17f, 0.27f),  // #242B45
            fogColor = new Color(0.05f, 0.07f, 0.11f),      // #0D121C
            fogDensity = 0.011f
        },
        // Row 4: Level 4 - Glacial Cavern
        new SceneLook
        {
            moodName = "Ice Cavern",
            sunColor = new Color(0.73f, 0.90f, 1.00f),      // #BAE6FF
            sunIntensity = 0.56f,
            sunEulerAngles = new Vector3(72f, -15f, 0f),
            ambientColor = new Color(0.24f, 0.36f, 0.48f),  // #3D5C7A
            fogColor = new Color(0.09f, 0.20f, 0.30f),      // #17334D
            fogDensity = 0.020f
        },
        // Row 5: Level 5 - Tempest Storm
        new SceneLook
        {
            moodName = "The Storm",
            sunColor = new Color(0.78f, 0.81f, 0.86f),      // #C7CFDB
            sunIntensity = 0.48f,
            sunEulerAngles = new Vector3(42f, 155f, 0f),
            ambientColor = new Color(0.33f, 0.38f, 0.44f),  // #546170
            fogColor = new Color(0.22f, 0.25f, 0.29f),      // #38404A
            fogDensity = 0.029f
        }
    };

    public float TargetSunIntensity { get; private set; }
    public Light DirectionalSun => directionalSun;

    private void Awake()
    {
        int index = SceneManager.GetActiveScene().buildIndex;
        if (looks == null || index < 0 || index >= looks.Length) return;

        SceneLook look = looks[index];
        TargetSunIntensity = look.sunIntensity;

        // Force Flat Ambient Mode so Skybox does not override ambientColor
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambientColor;

        // Exponential Squared Fog
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fogColor;
        RenderSettings.fogDensity = look.fogDensity;
        RenderSettings.fog = look.fogDensity > 0f;

        if (directionalSun == null)
        {
            directionalSun = FindFirstObjectByType<Light>();
        }

        if (directionalSun != null && directionalSun.type == LightType.Directional)
        {
            directionalSun.color = look.sunColor;
            directionalSun.intensity = look.sunIntensity;
            directionalSun.transform.rotation = Quaternion.Euler(look.sunEulerAngles);
        }
    }
}