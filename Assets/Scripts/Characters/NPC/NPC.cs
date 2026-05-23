using UnityEngine;

public class NPC : MonoBehaviour, IInteractable
{
    public WorldUI NPCWorldUI { get; private set; }
    private IDialog IDialog;

    public void Interact()
    {
        IDialog.GetCurrentDialog();
        IDialog.RunDialog();
    }

    private void Awake()
    {
        NPCWorldUI = GetComponentInChildren<WorldUI>();
        IDialog = GetComponent<IDialog>();
    }
}
