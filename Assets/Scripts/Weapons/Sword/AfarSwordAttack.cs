using Unity.VisualScripting;
using UnityEngine;

public class AfarSwordAttack : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 8f;
    [SerializeField]private Transform targetTransform;
    private Vector3 targetPosition;
    private Vector3 moveDirection;
    public bool canStart = false;
    private float overTime = 0f;

    public void Init(Transform targetPosition)
    {
        this.targetTransform = targetPosition;
    }

    private void Start()
    {
        if(targetTransform == null)
        {
            return;
        }

        targetPosition = targetTransform.position;
        targetPosition.y += 1f;
        moveDirection = (targetPosition - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(moveDirection);
    }

    private void FixedUpdate()
    {
        if(!canStart)
        {
            return;
        }

        overTime += Time.fixedUnscaledDeltaTime;

        transform.position += moveDirection * movementSpeed * Time.fixedUnscaledDeltaTime;

        if(Vector3.Distance(transform.position,targetPosition) <= 0.5f || overTime >= 5f || targetPosition == null)
        {
            overTime = 0f;

            Destroy(gameObject);
        }
    }
}
