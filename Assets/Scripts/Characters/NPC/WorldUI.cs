using UnityEngine;

public class WorldUI : MonoBehaviour
{
    private Transform textMeshPro;

    private void Awake()
    {
        InitUI();
    }

    public void RefreshUI(bool isRemind)
    {
        gameObject.SetActive(isRemind);
    }

    private void InitUI()
    {
        textMeshPro = transform.Find("DialogRemind/Remind");

        gameObject.SetActive(false);
    }
}
