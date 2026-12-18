using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class InventoryCell : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _IconSlot;
    private EventBus _inet;
    private int _index;

    public void Initialize(EventBus inet, int index)
    {
       _inet = inet;
       _index = index;

        _button.onClick.RemoveListener(OnCellClicked);
        _button.onClick.AddListener(OnCellClicked);
    }

    private void OnCellClicked()
    {
        _inet.NotifyInventoryCellClicked(_index);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnCellClicked);
        }
    }

    private void OnButtonClick()
    {
        
    }
}
