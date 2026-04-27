using UnityEngine;
using TMPro;
using TwoDesperados.Core;

public class StatsManager : MonoBehaviour
{
    public TextMeshProUGUI totalGamesText;
    public TextMeshProUGUI p1WinsText;
    public TextMeshProUGUI p2WinsText;
    public TextMeshProUGUI drawsText;
    public TextMeshProUGUI averageDurationText;

    public void UpdateUI(GameDataSO data)
    {
        totalGamesText.text = $"Total Games: {data.totalGames}";
        p1WinsText.text = $"Player 1 Wins: {data.p1Wins}";
        p2WinsText.text = $"Player 2 Wins: {data.p2Wins}";
        drawsText.text = $"Draws: {data.draws}";

        float average = 0;
        if (data.totalGames > 0)
        {
            average = data.totalDuration / data.totalGames;
        }

        System.TimeSpan t = System.TimeSpan.FromSeconds(average);
        averageDurationText.text = string.Format("Avg Duration: {0:D2}:{1:D2}", t.Minutes, t.Seconds);
    }
}
