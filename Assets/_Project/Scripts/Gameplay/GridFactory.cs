using UnityEngine;

namespace TwoDesperados.Gameplay
{
    public static class GridFactory
    {
        public static GridCell CreateCell(GameObject prefab, Transform parent, int index)
        {
            GameObject newObj = Object.Instantiate(prefab, parent);
            newObj.name = $"Cell_{index}";
            
            GridCell cell = newObj.GetComponent<GridCell>();
            if (cell != null)
            {
                cell.CellIndex = index;
            }
            return cell;
        }
    }
}
