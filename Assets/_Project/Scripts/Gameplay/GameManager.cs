using UnityEngine;
using System;
using TwoDesperados.Core;
using TwoDesperados.UI;

namespace TwoDesperados.Gameplay
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        public GameObject gridCellPrefab;
        public Transform gridParent;
        public HudManager hudManager;
        public GameOverManager gameOverPopup;

        [Header("UI Panels")]
        public GameObject settingsPanel;

        [Header("Data")]
        public GameDataSO gameData;
        public ThemeDataSO themeData;

        private int[] _boardData = new int[9];
        private TurnManager _turnManager;
        private Sprite _activeX;
        private Sprite _activeO;
        private bool _isGameOver = false;

        private void Start()
        {
            GameDataPersistence.Load(gameData);
            _turnManager = new TurnManager(9);
            _turnManager.SelectStartingPlayer();
            
            ThemeEntry currentTheme = themeData.GetTheme(gameData.selectedThemeIndex);
            _activeX = currentTheme.xSprite;
            _activeO = currentTheme.oSprite;

            hudManager.UpdateTurnStatus(_turnManager.CurrentPlayer);
            hudManager.StartTimer();
            SetupGrid();
        }

        private void SetupGrid()
        {
            for (int i = 0; i < 9; i++)
            {
                GridCell cell = GridFactory.CreateCell(gridCellPrefab, gridParent, i);
                cell.OnCellSelected += HandleCellClick;
                _boardData[i] = (int)Player.None;
            }
        }

        private void HandleCellClick(int index, GridCell cell)
        {
            if (_isGameOver || _boardData[index] != (int)Player.None) return;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlacement();

            _boardData[index] = (int)_turnManager.CurrentPlayer;
            cell.SetVisual(_turnManager.CurrentPlayer == Player.P1 ? _activeX : _activeO);
            hudManager.UpdatePlayerTurns(_turnManager.CurrentPlayer);

            if (_turnManager.CheckWin(_boardData))
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayWin();
                EndMatch(_turnManager.CurrentPlayer.ToString());
                return;
            }
            
            if (_turnManager.IsDraw())
            {
                EndMatch("Draw");
                return;
            }

            _turnManager.SwitchPlayer();
            hudManager.UpdateTurnStatus(_turnManager.CurrentPlayer);
        }

        private void EndMatch(string result)
        {
            _isGameOver = true;
            hudManager.StopTimer();
            float matchDuration = hudManager.GetFinalTime();

            gameData.totalGames++;
            gameData.totalDuration += matchDuration;

            if (result == "P1") gameData.p1Wins++;
            else if (result == "P2") gameData.p2Wins++;
            else gameData.draws++;

            GameDataPersistence.Save(gameData);
            gameOverPopup.Setup(result, matchDuration);
        }

        public void OpenSettings()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
                AudioManager.Instance.PlayPopup();
            }
            settingsPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();
            settingsPanel.SetActive(false);
        }
    }
}
