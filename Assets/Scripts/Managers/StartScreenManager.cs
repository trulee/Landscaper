using UnityEngine;

public class StartScreenManager : MonoBehaviour
{
    public void OnClickEnterSandboxMode()
    {
        LevelTransitionManager.Instance.OnClickEnterSandboxMode();
    }

    public void OnClickEnterCampaignMode()
    {
        LevelTransitionManager.Instance.OnClickEnterCampaignMode();

    }

}
