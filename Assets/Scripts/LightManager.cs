using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LightManager : MonoBehaviour
{
    public static float lightValue = 0.3f;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Volume volume;
    private ColorAdjustments colorAdjustments;
    private Vignette vignette;
    [SerializeField] private float damage = 0.002f;
    [SerializeField] private Player player;

    private void Awake()
    {
        if(volume.profile.TryGet(out colorAdjustments))
        {

        }
        if(volume.profile.TryGet(out vignette))
        {

        }
    }
    private void Update()
    {
        lightValue -= Time.deltaTime * damage;
        lightValue = Mathf.Clamp(lightValue, 0f, 1.1f);
        mainCamera.backgroundColor = new Color(lightValue, lightValue, lightValue);
        vignette.intensity.value = Mathf.Clamp(0.5f - lightValue / 2f, 0, 0.5f);
        if(lightValue > 1f)
        {
            colorAdjustments.saturation.value = Mathf.Clamp(-100 + (lightValue - 1f) * 1000f, -100f, 0f);
        }
        else
        {
            colorAdjustments.saturation.value = -100f;
        }
        if(lightValue <= 0f)
        {
            player.gameObject.SetActive(false);
        }
    }
}
