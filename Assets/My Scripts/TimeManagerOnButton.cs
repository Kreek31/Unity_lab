using UnityEngine;
using UnityEngine.InputSystem;

public class TimeManagerOnButton : MonoBehaviour
{
    public TimeManager manager;
    private InputAction button;
    void Start()
    {
        button = InputSystem.actions.FindAction("Player/Crouch");
        button.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (button.WasPressedThisFrame())
        {
            manager.OnActivate();
        }

        if (button.WasReleasedThisFrame())
        {
            manager.OnDeactivate();
        }
    }
}
