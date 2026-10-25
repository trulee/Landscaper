using System;
using System.Collections.Generic;
using UnityEngine;

public class LightController : MonoBehaviour
{
    [SerializeField] Camera _mainCamera;
    [SerializeField] Animator _sunAnimator;
    [SerializeField] Animator _camAnimator;
    [SerializeField] Light _light;
    public List<LightState> LightStates; // These states are set in the inspector, and then I have to make an animation for each transition
    int _currentStateIndex = 0;

    void Start()
    {
        // Default to first state 
        _currentStateIndex = 0;
        SetLightState();
    }

    [ContextMenu("Trigger Time Change")]
    public void TransitionToNextPhase()
    {
        _currentStateIndex++;
        if (_currentStateIndex == LightStates.Count) { _currentStateIndex = 0; }

        // Call the animations
        _sunAnimator.SetTrigger("Next");
        _camAnimator.SetTrigger("Next");
    }

    public void OnEndAnimation()
    {
        // Set the new values
        SetLightState();
    }

    private void SetLightState()
    {
        LightState state = LightStates[_currentStateIndex];
        _mainCamera.backgroundColor = state.BackgroundColor;
        transform.eulerAngles = state.LightAngle;
        _light.color = state.LightColor;
        _light.intensity = state.LightIntensity;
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
