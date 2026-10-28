using System;
using System.Collections.Generic;
using UnityEngine;

public class LightController : MonoBehaviour
{
    [SerializeField] Camera _mainCamera;
    [SerializeField] Animator _sunAnimator;
    [SerializeField] Animator _camAnimator;
    [SerializeField] Light _light;
    [SerializeField] LightChangeButton _button;
    public List<LightState> LightStates; // These states are set in the inspector, and then I have to make an animation for each transition
    // 0 - > Day
    // 1 -> Evening
    // 2 -> Night
    public int CurrentStateIndex { get; private set; } = 0;

    public void SetStateByIndex(int index)
    {
        // Default to first state 
        CurrentStateIndex = index;
        SetLightState();

    }


    [ContextMenu("Trigger Time Change")]
    public void TransitionToNextPhase()
    {
        CurrentStateIndex++;
        if (CurrentStateIndex == LightStates.Count) { CurrentStateIndex = 0; }

        // Call the animations
        _sunAnimator.enabled = true;
        _camAnimator.enabled = true;

        _sunAnimator.SetInteger("StateIndex", CurrentStateIndex);
        _camAnimator.SetInteger("StateIndex", CurrentStateIndex);

        _sunAnimator.SetTrigger("Switch");
        _camAnimator.SetTrigger("Switch");

    }

    public void OnEndAnimation()
    {
        _sunAnimator.enabled = false;
        _camAnimator.enabled = false;
        // Set the new values
        // SetLightState();
    }

    [ContextMenu("Trigger lighting setup")]
    public void SetLightState()
    {
        Debug.Log("Set Light State " + CurrentStateIndex);
        LightState state = LightStates[CurrentStateIndex];
        _mainCamera.backgroundColor = state.BackgroundColor;
        transform.eulerAngles = state.LightAngle;
        _light.color = state.LightColor;
        _light.intensity = state.LightIntensity;
        _button.SetSprite(CurrentStateIndex);
    }
}

[Serializable]
public struct LightState
{
    public Color BackgroundColor;
    public Color LightColor;
    public Vector3 LightAngle;
    public float LightIntensity;
}
