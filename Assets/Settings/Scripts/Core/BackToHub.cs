using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToHub : MonoBehaviour
{
    [SerializeField] string hubSceneName = "Hub3D";

    public void GoHub()
    {
        // Optionnel: empêcher double clic
        if (SceneManager.GetActiveScene().name != hubSceneName)
            SceneManager.LoadScene(hubSceneName);
        else
            SceneManager.LoadScene(hubSceneName);
    }
}
