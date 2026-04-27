using UnityEngine;
using TMPro;
using TwoDesperados.Core;

namespace TwoDesperados.Gameplay
{
    public class HudManager : MonoBehaviour
    {
        [Header("HUD Settings")]
        public TextMeshProUGUI turnStatus;
        public TextMeshProUGUI playerOneTurns;
        public TextMeshProUGUI playerTwoTurns;
        public TextMeshProUGUI totalTime;

        private int _playerOneTurns = 0;
        private int _playerTwoTurns = 0;
        private float _elapsedTime = 0f;
        private bool _isTimerRunning = false;

        public void StartTimer() => _isTimerRunning = true;
        public void StopTimer() => _isTimerRunning = false;
        public float GetFinalTime() => _elapsedTime;

        private void Start()
        {
            playerOneTurns.text = $"Player 1: {_playerOneTurns}";
            playerTwoTurns.text = $"Player 2: {_playerTwoTurns}";
            totalTime.text = "Time: 00:00";
        }

        private void Update()
        {
            if (_isTimerRunning)
            {
                _elapsedTime += Time.deltaTime;
                DisplayTime(_elapsedTime);
            }
        }
            
        public void UpdateTurnStatus(Player player)
        {
            string symbol = player == Player.P1 ? "(X)" : "(O)";
            turnStatus.text = $"Player {(int)player} Turn {symbol}";
        }

        public void UpdatePlayerTurns(Player player)
        {
            if (player == Player.P1)
            {
                _playerOneTurns++;
                playerOneTurns.text = $"Player 1: {_playerOneTurns}";
            }
            else
            {
                _playerTwoTurns++;
                playerTwoTurns.text = $"Player 2: {_playerTwoTurns}";
            }
        }

        private void DisplayTime(float timeToDisplay)
        {
            System.TimeSpan t = System.TimeSpan.FromSeconds(timeToDisplay);
            totalTime.text = string.Format("Time: {0:D2}:{1:D2}", t.Minutes, t.Seconds);
        }
    }
}