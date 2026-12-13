using UnityEngine;

public class WhiteScreen : MonoBehaviour
{
    [SerializeField] private LightManager lm;
    void EndGame()
    {
        lm.EndGame();
    }
}
