using UnityEngine;

public class BasePanel : MonoBehaviour
{
    protected bool isStopTime;

    protected new string name;

    protected virtual void Awake()
    {
        isStopTime = true;

        //Time.timeScale = 0f;
        
        GameManager.Instance.currentPanelType = PanelType.uiPanel;
    }

    public virtual void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }

    public virtual void OpenPanel(string name)
    {
        this.name = name;

        AddInputActionsCallbacks();
        GameManager.Instance.RemoveLockMouse();
        SetActive(true);
    }

    public virtual void ClosePanel()
    {
        RemoveInputActionCallbacks();
        GameManager.Instance.AddLockMouse();
        SetActive(false);
    }

    protected virtual void AddInputActionsCallbacks()
    {
        
    }

    protected virtual void RemoveInputActionCallbacks()
    {
        
    }
}
