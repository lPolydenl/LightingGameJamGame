using UnityEngine;

public class LightManager : MonoBehaviour
{
    public static float lightValue = 0f;
    [SerializeField] private Camera mainCamera;

    private void Update()
    {
        mainCamera.backgroundColor = new Color(lightValue, lightValue, lightValue);
    }
}
