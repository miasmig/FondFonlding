using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject _startingPopUp;

    private void GameManagerOnOnGameStateChanged (GameManager.GameState state)
    {
        _startingPopUp.SetActive(state == GameManager.GameState.StartingScreen);
    }

}
