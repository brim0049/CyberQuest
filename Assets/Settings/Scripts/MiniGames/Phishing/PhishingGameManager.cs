using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;   // ← pour charger la scène
using System.Collections;
using System.Collections.Generic;

public class PhishingGameManager : MonoBehaviour
{
    public static PhishingGameManager Instance;

    [Header("Cards")]
    public Transform cardContainer;
    public GameObject emailCardPrefab;

    [Header("UI")]
    public Text scoreText;
    public int targetScore = 10;

    [Header("Exit to Hub")]
    public string hubScene = "Hub3D";   // ← nom exact de ta scène Hub dans Build Settings
    public float autoExitDelay = 0f;    // 0 = immédiat ; sinon délai en secondes (ex: 1.2f)

    int score = 0;
    Queue<EmailData> deck;
    bool gameEnded = false;             // ← bloque le jeu une fois terminé

    void Awake() { Instance = this; }

    void Start()
    {
        deck = new Queue<EmailData>(EmailBank.Generate(20));
        SpawnNext();
        UpdateUI();
    }

    public void Resolve(EmailCard card, bool correct)
    {
        if (gameEnded) return; // sécurité

        score += correct ? 1 : -1;
        if (!correct) Debug.Log("Indice manqué: " + card.data.hint);

        Destroy(card.gameObject);

        // condition de fin
        if (score >= targetScore)
        {
            EndGame(true);
            return;
        }

        // s'il reste des cartes, on continue
        if (deck.Count > 0)
        {
            SpawnNext();
        }
        else
        {
            EndGame(false);
        }

        UpdateUI();
    }

    void SpawnNext()
    {
        var data = deck.Dequeue();
        var go = Instantiate(emailCardPrefab, cardContainer);
        go.GetComponent<EmailCard>().Bind(data);
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = $"Score: {score}/{targetScore}";
    }

    void EndGame(bool success)
    {
        if (gameEnded) return;
        gameEnded = true;

        Debug.Log(success ? "Bravo !" : "Essayez encore.");

        // retour automatique au Hub
        if (autoExitDelay <= 0f)
        {
            SceneManager.LoadScene(hubScene);     // immédiat
        }
        else
        {
            StartCoroutine(LoadHubAfter(autoExitDelay));  // avec délai
        }
    }

    IEnumerator LoadHubAfter(float t)
    {
        yield return new WaitForSeconds(t);
        SceneManager.LoadScene(hubScene);
    }
}
