using Unity.VisualScripting;
using UnityEngine;

public class PausePanelController : MonoBehaviour
{

    private EventBus _inet;
    [SerializeField] private GameObject _pausePanel;
    
    private void SetPanelState(GameState state)
    {
        bool isActive = state == GameState.Paused;
        _pausePanel.SetActive(isActive);
    }
}
