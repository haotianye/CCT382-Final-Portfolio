
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class EncounterManager : MonoBehaviour
{
    public TMP_Text resultText;

    private bool gameEnded = false;

    private void Start()
    {
        Time.timeScale = 1f;
        resultText.text = "";
    }

    public void Win()
    {
        EndGame(true);
    }

    public void Lose()
    {
        EndGame(false);
    }

    private void EndGame(bool victory)
    {
        if (gameEnded) return;

        gameEnded = true;

        resultText.text = victory
            ? "VICTORY\nPress R to Restart"
            : "GAME OVER\nPress R to Restart";

        resultText.color = victory
            ? Color.green
            : Color.red;

        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (gameEnded &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }
    }
}
