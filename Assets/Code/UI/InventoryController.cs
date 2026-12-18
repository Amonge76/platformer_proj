using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
     private EventBus _inet;
    private int index = 0;
    [SerializeField] private GameObject _InventoryPanel;
    [SerializeField] private List<InventoryCell> inventoryCells;

    private void Awake()
    {
        _inet = GameManager.Instance.Inet;
        _inet._onGameStateChanged += OnUIGameStateChanged;
        InitInventoryCells();
    }

    private void OnDisable()
    {
        _inet._onGameStateChanged -= OnUIGameStateChanged;
    }

    private void OnUIGameStateChanged(GameState state)
    {
       if(state == GameState.Paused)
        {
            _InventoryPanel.SetActive(true);
        }
        else
        {
            _InventoryPanel.SetActive(false);
        }
    }

    private void InitInventoryCells()
    {
        foreach (var cell in inventoryCells)
        {
            cell.Initialize(_inet, index);
            index++;
        }
    }
}
