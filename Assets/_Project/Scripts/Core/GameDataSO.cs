using UnityEngine;

namespace TwoDesperados.Core
{
    [CreateAssetMenu(fileName = "GameData", menuName = "TicTacToe/GameData")]
    public class GameDataSO : ScriptableObject
    {
        public int totalGames;
        public int p1Wins;
        public int p2Wins;
        public int draws;
        public float totalDuration;
        public int selectedThemeIndex;
        public bool isMusicOn = true;
        public bool isSfxOn = true;
    }
}