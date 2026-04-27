using UnityEngine;
using UnityEngine.UI;
using System;

namespace TwoDesperados.Gameplay
{
    public class GridCell : MonoBehaviour
    {
        public event Action<int, GridCell> OnCellSelected;
        [SerializeField] private Image _iconImage;
        private int _cellIndex;
        private Button _button;

        public int CellIndex { get => _cellIndex; set => _cellIndex = value; }

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button?.onClick.AddListener(() => OnCellSelected?.Invoke(_cellIndex, this));
        }

        public void SetVisual(Sprite sprite)
        {
            if (this == null || _iconImage == null) return; 
            
            _iconImage.sprite = sprite;
            _iconImage.enabled = sprite != null;
            if (_button != null) _button.interactable = false;
        }
    }
}
