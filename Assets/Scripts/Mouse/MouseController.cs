using UnityEngine;

public class MouseController : SinglemonoBase<MouseController>
{
    private CursorLockMode originalLockMode;
    private bool originalVisibility;

    protected override void Awake()
    {
        base.Awake();

        originalLockMode = Cursor.lockState;
        originalVisibility = Cursor.visible;
    }

    public void LockMouse()
    {
        if (GameManager.Instance.currentPanelType == PanelType.uiPanel) return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnLockMouse()
    {
        if (GameManager.Instance.currentPanelType == PanelType.uiPanel) return;

        Cursor.lockState = originalLockMode;
        Cursor.visible = originalVisibility;
    }
}
