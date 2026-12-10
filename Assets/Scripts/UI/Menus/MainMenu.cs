using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private MapDataLoader dataLoader;
    [SerializeField] private MapWaveManager waveManager;
    [SerializeField] private MainHUD mainHud;

    public void OnStartButtonPressed()
    {
        dataLoader.SetAllFacesActive(true);
        waveManager.StartAllWaves();
        mainHud.targetAlpha = 1f;
        Destroy(this.gameObject);
    }

    public void OnOptionsButtonPressed()
    {
        Debug.Log("To implement!");
    }

    public void OnQuitButtonPressed()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
