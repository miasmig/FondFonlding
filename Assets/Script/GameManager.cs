using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState State;
    public static event Action<GameState> OnGameStateChanged;
    [SerializeField] private GameObject _disableThis;
    [SerializeField] private GameObject _disableThis2;
    [SerializeField] private GameObject _disableThis3;
    [SerializeField] private GameObject _disableThis4;
    [SerializeField] private GameObject _levelEndPopUp;
    [SerializeField] private GameObject _makeAppear;
    

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateGameState(GameState.StartingScreen);
    }


    public void UpdateGameState(GameState newState)
    {
        State = newState;

        switch (newState)
        {
            case GameState.StartingScreen:
            HandleStartingScreen();
                break;
            case GameState.FirstNeutral:
            HandleFirstNeutral();
                break;
            case GameState.Neutral:
            HandleNeutral();
                break;
            case GameState.Folding:
            HandleFolding();
                break;
            case GameState.EndLevel:
            HandleEndLevel();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }

        OnGameStateChanged?.Invoke(newState);

    }

    private void HandleFirstNeutral()
    {
        
    }

    private void HandleNeutral()
    {
    _disableThis.GetComponent<tapOnObjecct>().enabled = true;
    _disableThis2.GetComponent<tapOnObjecct>().enabled = true;
    _disableThis3.GetComponent<tapOnObjecct>().enabled = true;
    _disableThis4.GetComponent<tapOnObjecct>().enabled = true;
    _makeAppear.SetActive(true);
    }
    private void HandleStartingScreen()
    {
        
    }

    private void HandleFolding()
    {
    _disableThis.GetComponent<tapOnObjecct>().enabled = false;
    _disableThis2.GetComponent<tapOnObjecct>().enabled = false;
    _disableThis3.GetComponent<tapOnObjecct>().enabled = false;
    _disableThis4.GetComponent<tapOnObjecct>().enabled = false;
        
    }

    private void HandleEndLevel()
    {
        Invoke("endPopUpNow", 1);
        Invoke("playWinSound",1);
        
    }

    private void endPopUpNow()
    {
        _levelEndPopUp.SetActive(true);
    }

    private void playWinSound()
    {
        AudioManager.Instance.playWinSound();
    }

   public enum GameState
    {
        StartingScreen,
        FirstNeutral,
        Neutral,
        Folding,
        EndLevel,
    }
}



