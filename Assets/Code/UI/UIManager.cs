using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.XR;

public class UIManager : MonoBehaviour
{
    public UiState CurrentState {get; private set;} = UiState.Systems;
    private EventBus _inet;

    public void Init(EventBus Inet)
    {
        _inet = Inet;
        _inet._onButtonClick += OnUiButton;
        _inet._onGameStateRequest += OnGameStateChanged;
        _inet._onInventory += OnInventoryRequest;
    }

    private void OnUiButton(ButtonType button)
    {
        switch(button)
        {
            case ButtonType.Start:
            _inet.RequestGameState(GameState.Game);
            break;

            case ButtonType.MainMunu:
            ChangeState(UiState.MainMenu);
            break;

            case ButtonType.Exit:
            Application.Quit();
            // STACK OVERFLOW
            // CREASHß
            break;

            case ButtonType.Setting:
            //
            break;

            case ButtonType.Resume:
            _inet.TriggerEscape();
            break;
        }
    }

    private void ChangeState(UiState newState)
    {
        if(CurrentState == newState) return;
        switch(newState)
        {
            case UiState.Playing:
            //
            break;

             case UiState.MainMenu:
            //
            break;

             case UiState.Pause:
            //
            break;

             case UiState.GameOver:
            //
            break;
        }
        CurrentState = newState;
        _inet.NotifyUIGameState(newState);
    }

    private void OnDestroy()
    {
        if(_inet != null)
        {
            _inet._onButtonClick -= OnUiButton;
        }
    }

    private void OnGameStateChanged(GameState newState)
    {
        switch(newState)
        {
            case GameState.Game:
            ChangeState(UiState.Playing);
            break;

            case GameState.MainMenu:
            ChangeState(UiState.MainMenu);
            break;

            case GameState.Paused:
            ChangeState(UiState.Pause);
            break;

            case GameState.Inventory:
            ChangeState(UiState.Inventory);
            break;

            case GameState.GameOver:
            ChangeState(UiState.GameOver);
            break;
        }
    }

    private void OnInventoryRequest()
    {
        if (CurrentState == UiState.Inventory)
        {
            ChangeState(UiState.Playing);
        }
        else
        {
           ChangeState(UiState.Inventory); 
        }
    }


}


public enum UiState
{
    Systems,
    MainMenu,
    Playing,
    Pause,
    Inventory,
    GameOver,

}
