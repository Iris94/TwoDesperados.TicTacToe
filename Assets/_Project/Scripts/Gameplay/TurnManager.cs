using UnityEngine;
using System;
using Random = UnityEngine.Random;
using TwoDesperados.Core;

namespace TwoDesperados.Gameplay
{
    public class TurnManager
    {
        private int _maxTurns;
        private int _currentTurn;
        private Player _currentPlayer;

        public Player CurrentPlayer => _currentPlayer;

        public TurnManager(int maxTurns)
        {
            _maxTurns = maxTurns;
            _currentTurn = 1;
        }

        public void SelectStartingPlayer()
        {
            _currentPlayer = (Random.Range(1, 3) == 1) ? Player.P1 : Player.P2;
        }

        public bool IsDraw() => _currentTurn >= _maxTurns;

        public void SwitchPlayer()
        {
            _currentPlayer = (_currentPlayer == Player.P1) ? Player.P2 : Player.P1;
            _currentTurn++;
        }

        public bool CheckWin(int[] board)
        {
            return WinCondition.CheckWin(board, (int)_currentPlayer);
        }
    }
}
