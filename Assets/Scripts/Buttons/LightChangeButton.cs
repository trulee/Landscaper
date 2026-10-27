using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LightChangeButton : MonoBehaviour
{
    [SerializeField] Image _iconComponent;

    [SerializeField] List<Sprite> _sprites;
    [SerializeField] LightController _lightController;

    void Start()
    {
        _iconComponent.sprite = _sprites[_lightController.CurrentStateIndex];
    }

    public void OnClick()
    {
        _lightController.TransitionToNextPhase();
        _iconComponent.sprite = _sprites[_lightController.CurrentStateIndex];
    }
}
