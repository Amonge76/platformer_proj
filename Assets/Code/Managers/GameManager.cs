
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private EventBus _inet;
    [SerializeField] private PlayersInputMng _inputMng;
    [SerializeField] private UIManager _UiMng;
    public EventBus Inet => _inet;
    public static GameManager Instance {get; private set;} //Я АВТАРІТЕТ
    
    private GameState _gameState = GameState.System;
    public GameState GameState => _gameState;

    private void Awake()
    {

        if(Instance != null)
        {
            Destroy(this);
        }
    
        Instance = this;
   
        DontDestroyOnLoad(this);

        _UiMng.Init(_inet);
        

        _inputMng.Init(_inet);
        _inet._onGameStateRequest += OnStateRequest;
        _inet._onEscape += PauseRequest;

        OnStateRequest(GameState.MainMenu);
    }

    public void PauseRequest()
    {
        if (_gameState == GameState.Game || _gameState == GameState.Playing)
        {
            OnStateRequest(GameState.Paused);
        }
        else if (_gameState == GameState.Paused)
        {
            OnStateRequest(GameState.Playing);
        }
        Debug.Log("puseR");
    }

    private void ChangeGameState(float time)
    {
        Time.timeScale = time;
    }
    private void OnStateRequest(GameState state)
    {
        if(_gameState == state) return;

        switch(state)
        {
            case GameState.Game:
            ChangeGameState(1f);
            //state
            LoadToScene(SceneList._gameScene);
            break;

            case GameState.MainMenu:
            LoadToScene(SceneList._mainScene);
            break;

            case GameState.Paused:
            if(_gameState == GameState.GameOver || _gameState == GameState.MainMenu) return;
            ChangeGameState(0);
             Debug.Log("pausestate");
            // stack overflow
            break;

            case GameState.Playing:
            if(_gameState == GameState.GameOver || _gameState == GameState.MainMenu) return;
            ChangeGameState(1);
            break;

            case GameState.GameOver:
            break;

        }
        _inet.NotifyGameState(state);
        _gameState = state;
    }

    private void LoadToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }



}

public enum GameState
{
    Game,
    Playing,
    Paused,
    MainMenu,
    Inventory,
    GameOver,
    System,

}