using Unity.VisualScripting;
using UnityEngine;

public class PausePanelController : MonoBehaviour
{

    private EventBus _inet;
    [SerializeField] private GameObject _pausePanel;

    private void Awake()
    {
        _inet = GameManager.Instance.Inet;
        _inet._onGameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        _inet._onGameStateChanged -= OnGameStateChanged;
    }

    private void OnGameStateChanged(GameState state)
    {
         Debug.Log("pauseUI");
       if(state == GameState.Paused)
        {
            _pausePanel.SetActive(true);
        }
        else
        {
            _pausePanel.SetActive(false);
        }
    }
}
