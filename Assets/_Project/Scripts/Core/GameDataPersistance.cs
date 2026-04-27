using UnityEngine;

namespace TwoDesperados.Core
{
    public static class GameDataPersistence
    {
        private const string TotalGamesKey = "TotalGames";
        private const string P1WinsKey = "P1Wins";
        private const string P2WinsKey = "P2Wins";
        private const string DrawsKey = "Draws";
        private const string DurationKey = "TotalDuration";
        private const string SelectedThemeKey = "SelectedTheme";
        private const string MusicKey = "MusicEnabled";
        private const string SfxKey = "SfxEnabled";

        public static void Load(GameDataSO data)
        {
            data.totalGames = PlayerPrefs.GetInt(TotalGamesKey, 0);
            data.p1Wins = PlayerPrefs.GetInt(P1WinsKey, 0);
            data.p2Wins = PlayerPrefs.GetInt(P2WinsKey, 0);
            data.draws = PlayerPrefs.GetInt(DrawsKey, 0);
            data.totalDuration = PlayerPrefs.GetFloat(DurationKey, 0f);
            data.selectedThemeIndex = PlayerPrefs.GetInt(SelectedThemeKey, 0);
            data.isMusicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
            data.isSfxOn = PlayerPrefs.GetInt(SfxKey, 1) == 1;
        }

        public static void Save(GameDataSO data)
        {
            PlayerPrefs.SetInt(TotalGamesKey, data.totalGames);
            PlayerPrefs.SetInt(P1WinsKey, data.p1Wins);
            PlayerPrefs.SetInt(P2WinsKey, data.p2Wins);
            PlayerPrefs.SetInt(DrawsKey, data.draws);
            PlayerPrefs.SetFloat(DurationKey, data.totalDuration);
            PlayerPrefs.SetInt(SelectedThemeKey, data.selectedThemeIndex);
            PlayerPrefs.SetInt(MusicKey, data.isMusicOn ? 1 : 0);
            PlayerPrefs.SetInt(SfxKey, data.isSfxOn ? 1 : 0);
            
            PlayerPrefs.Save();
        }
    }
}
