using UnityEngine;
using UnityEngine.UI;

public class DayNightSwitcher : MonoBehaviour
{
    public Material daySkybox, nightSkybox;
    public Light directionalLight;
    public Button changeButton;
    public float dayIntensity = 1f, nightIntensity = 0.2f;
    bool isDay = true;

    void Start()
    {
        if (changeButton != null)
            changeButton.onClick.AddListener(ToggleDayNight);
    }

    public void ToggleDayNight()
    {
        isDay = !isDay;
        RenderSettings.skybox = isDay ? daySkybox : nightSkybox;
        DynamicGI.UpdateEnvironment();
        if (directionalLight)
            directionalLight.intensity = isDay ? dayIntensity : nightIntensity;
    }
}
