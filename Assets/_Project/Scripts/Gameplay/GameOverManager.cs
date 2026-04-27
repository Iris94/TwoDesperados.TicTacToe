using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using TwoDesperados.Core;
using TwoDesperados.UI;

public class GameOverManager : MonoBehaviour 
{
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI durationText;

    public void Setup(string winnerName, float duration)
    {
        AudioManager.Instance.PlayPopup();
        gameObject.SetActive(true);
        resultText.text = winnerName == "Draw" ? "It's a Draw!" : $"{winnerName} Wins!";
        
        System.TimeSpan t = System.TimeSpan.FromSeconds(duration);
        durationText.text = string.Format("Duration: {0:D2}:{1:D2}", t.Minutes, t.Seconds);
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        AudioManager.Instance.PlayButtonClick();
    }

    public void Exit()
    {
        AudioManager.Instance.PlayButtonClick();
        SceneManager.LoadScene(SceneNames.Menu);
    }
}
