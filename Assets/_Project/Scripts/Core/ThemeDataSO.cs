using UnityEngine;

namespace TwoDesperados.Core
{
    [System.Serializable]
    public class ThemeEntry
    {
        public Sprite xSprite;
        public Sprite oSprite;
    }

    [CreateAssetMenu(fileName = "ThemeData", menuName = "TicTacToe/ThemeData")]
    public class ThemeDataSO : ScriptableObject
    {
        public ThemeEntry[] availableThemes;

        public ThemeEntry GetTheme(int index)
        {
            if (index < 0 || index >= availableThemes.Length) return availableThemes[0];
            
            return availableThemes[index];
        }
    }
}
