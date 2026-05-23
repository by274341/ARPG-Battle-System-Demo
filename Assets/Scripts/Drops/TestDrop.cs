using UnityEngine;

public class TestDrop : MonoBehaviour
{
    private FoundTarget target;

    private Vector3 targetDirection;

    [SerializeField] private float movementSpeed = 4f;

    private void Awake()
    {
        target = GetComponent<FoundTarget>();
    }

    private void Update()
    {
        target.FindNearestTarget("Player");

        if(target.GetCurrentTarget() != null)
        {
            targetDirection = (target.GetCurrentTarget().transform.position - transform.position).normalized;
            targetDirection.y = 0f;
            transform.position += targetDirection * movementSpeed * Time.unscaledDeltaTime;

            if(Vector3.Distance(transform.position, target.GetCurrentTarget().transform.position) < 0.5f)
            {
                //GameManager.Instance.GetItemById(8);
                gameObject.SetActive(false);
            }
        }
    }
}
