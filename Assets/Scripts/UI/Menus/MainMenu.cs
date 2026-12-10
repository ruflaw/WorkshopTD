using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject map;

    private MapDataLoader dataLoader;
    private MapWaveManager waveManager;

    private void Start()
    {
        dataLoader = map.GetComponent<MapDataLoader>();
        waveManager = map.GetComponent<MapWaveManager>();
    }

    public void OnStartButtonPressed()
    {
        dataLoader.SetAllFacesActive(true);
        waveManager.StartAllWaves();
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
