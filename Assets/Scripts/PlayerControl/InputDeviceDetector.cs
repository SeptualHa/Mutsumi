using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class InputDeviceDetector : MonoBehaviour
{
    public static InputDeviceDetector Instance;
    InputDevice currentDevice;
    public bool GamepadActive;

    [SerializeField] UnityEvent onSwitchToKeyboard;
    [SerializeField] UnityEvent onSwitchToMouse;
    [SerializeField] UnityEvent onSwitchToGamepad;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    private void OnEnable()
    {
        InputSystem.onActionChange += ChangeCurrentDevice;
    }

    private void OnDisable()
    {
        InputSystem.onActionChange -= ChangeCurrentDevice;
    }

    void Start()
    {
    }


    void Update()
    {
    }

    public void SwitchToKeyboard()
    {
        Debug.Log("Switch to Keyboard");
    }

    public void SwitchToMouse()
    {
        Debug.Log("Switch to Mouse");
    }

    public void SwitchToGamepad()
    {
        Debug.Log("Switch to Gamepad");
    }

    void ChangeCurrentDevice(object obj, InputActionChange change)
    {
        if (!change.Equals(InputActionChange.ActionStarted)) return;

        InputDevice device = currentDevice;
        currentDevice = ((InputAction)obj).activeControl.device;
        if (currentDevice != device)
        {
            if (currentDevice.Equals(Gamepad.current))
            {
                GamepadActive = true;
                onSwitchToGamepad.Invoke();
            }
            else
            {
                GamepadActive = false;

                if (currentDevice.Equals(Keyboard.current))
                {
                    onSwitchToKeyboard.Invoke();
                }
                else if (currentDevice.Equals(Mouse.current))
                {
                    onSwitchToMouse.Invoke();
                }
            }
        }

    }

}
