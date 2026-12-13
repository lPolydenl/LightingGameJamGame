using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class LightManager : MonoBehaviour
{
    public static float lightValue = 0.3f;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Volume volume;
    private ColorAdjustments colorAdjustments;
    private Vignette vignette;
    [SerializeField] private float damage = 0.002f;
    [SerializeField] private Player player;
    [SerializeField] private GameObject loseScreen;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioClip winMusicClip;
    [SerializeField] private AudioSource winSFX;
    [SerializeField] private GameObject whiteScreen;
    [SerializeField] private Image lightBar;

    private bool stop = false;
    private void Awake()
    {
        lightValue = 0.3f;
        if (volume.profile.TryGet(out colorAdjustments))
        {
            
        }
        if (volume.profile.TryGet(out vignette))
        {

        }
    }
    private void Update()
    {
        if (!stop)
        {
            lightValue -= Time.deltaTime * damage;
            lightValue = Mathf.Clamp(lightValue, 0f, 1.1f);
            //mainCamera.backgroundColor = new Color(lightValue, lightValue, lightValue);
            if(lightValue < 1f)
            {
                lightBar.fillAmount = lightValue * 0.8f;
            }
            else
            {
                lightBar.fillAmount = 0.8f + lightValue / 1.1f * 0.2f;
            }
                vignette.intensity.value = Mathf.Clamp(0.5f - lightValue / 2f, 0, 0.5f);
            if (lightValue > 1f)
            {
                colorAdjustments.saturation.value = Mathf.Clamp(-100 + (lightValue - 1f) * 1000f, -100f, 0f);
            }
            else
            {
                colorAdjustments.saturation.value = -100f;
            }
            if (lightValue <= 0f)
            {
                player.Die();
                stop = true;
            }
        }
    }
    public IEnumerator Lose()
    {
        yield return new WaitForSeconds(1.5f);
        Time.timeScale = 0f;
        music.Stop();
        loseScreen.SetActive(true);
    }
    public void Win()
    {
        Time.timeScale = 0f;
        whiteScreen.SetActive(true);
        whiteScreen.GetComponent<Animator>().SetTrigger("win");
        winSFX.Play();
    }
    public void EndGame()
    {
        music.clip = winMusicClip;
        music.Play();
        winScreen.SetActive(true);
        winScreen.GetComponent<Animator>().SetTrigger("win");
    }
}
