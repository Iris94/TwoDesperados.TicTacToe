namespace TwoDesperados.Gameplay
{
    public static class WinCondition
    {
        private static readonly int[][] WinConditions = new int[][]
        {
            new int[] {0, 1, 2}, new int[] {3, 4, 5}, new int[] {6, 7, 8},
            new int[] {0, 3, 6}, new int[] {1, 4, 7}, new int[] {2, 5, 8},
            new int[] {0, 4, 8}, new int[] {2, 4, 6}
        };

        public static bool CheckWin(int[] board, int player)
        {
            foreach (var condition in WinConditions)
            {
                if (board[condition[0]] == player && 
                    board[condition[1]] == player && 
                    board[condition[2]] == player)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
