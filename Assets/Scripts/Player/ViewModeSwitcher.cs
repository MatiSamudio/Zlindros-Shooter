
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ViewModeSwitcher : MonoBehaviour
{
    [Header("Cámaras")]
    public CinemachineCamera thirdPersonCam;
    public CinemachineCamera firstPersonCam;

    [Header("Estado")]
    public bool isFirstPerson = false;

    PlayerInput _playerInput;
    InputAction _toggleViewAction;

    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>() ?? GetComponentInParent<PlayerInput>();
    }

    void OnEnable()
    {
        if (_playerInput != null)
        {
            var actions = _playerInput.actions;
            _toggleViewAction = actions["ToggleView"];

            if (_toggleViewAction != null)
                _toggleViewAction.started += OnToggleView;
        }

        ApplyState(); // asegura estado inicial correcto
    }

    void OnDisable()
    {
        if (_toggleViewAction != null)
            _toggleViewAction.started -= OnToggleView;
    }

    void OnToggleView(InputAction.CallbackContext ctx)
    {
        isFirstPerson = !isFirstPerson;
        ApplyState();
    }

    void ApplyState()
    {
        if (!thirdPersonCam || !firstPersonCam) return;

        if (isFirstPerson)
        {
            firstPersonCam.Priority = 20;
            thirdPersonCam.Priority = 10;
        }
        else
        {
            firstPersonCam.Priority = 10;
            thirdPersonCam.Priority = 20;
        }
    }
}
