using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerInputSystem inputSystem { get; private set; }
    public PlayerInputSystem.PlayerActions playerActions { get; private set; }

    public float longPressDuration = 1f;
    public float pressStartTime;
    public bool isPress;

    private void Awake()
    {
        inputSystem = new PlayerInputSystem();
        playerActions = inputSystem.Player;
    }

    private void OnEnable()
    {
        inputSystem.Enable();
    }

    private void OnDisable()
    {
        inputSystem.Disable();
    }

    public void DisableActionFor(InputAction inputAction,float seconds)
    {
        StartCoroutine(DisableAction(inputAction,seconds));
    }

    private IEnumerator DisableAction(InputAction inputAction,float seconds)
    {
        inputAction.Disable();
        yield return new WaitForSeconds(seconds);
        inputAction.Enable();
    }

    public void StartDisableActionFor(InputAction inputAction)
    {
        inputAction.Disable();
    }

    public void OverDisableActionFor(InputAction inputAction)
    {
        inputAction.Enable();
    }
}
