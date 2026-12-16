using UnityEngine;
using UnityEngine.SceneManagement;

public class ZooMenu : MonoBehaviour
{
    public void OnMainMenuButtonPressed()
    {
        SceneManager.LoadScene("FinalScene");
    }
}
