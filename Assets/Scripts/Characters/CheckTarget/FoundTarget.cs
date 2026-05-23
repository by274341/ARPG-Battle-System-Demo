using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FoundTarget : MonoBehaviour
{
    [SerializeField] private float foundRadius = 12f;
    [SerializeField] private List<LayerMask> targetLayMasks;

    [Header("扇形检测")]
    [SerializeField] private float fanAngle = 60f;
    public bool useFanAngle { get; private set; } = false;
    
    private Collider[] hits;
    private List<Collider> detectedTargets;

    [SerializeField] private Transform currentTarget;

    public void FindNearestTarget(string layerName)
    {
        int targetLayerIndex = LayerMask.NameToLayer(layerName);
        if(targetLayerIndex == -1)
        {
            Debug.LogError($"找不到名为 {layerName} 的图层");
            currentTarget = null;

            return;
        }

        bool isLayerValid = false;
        foreach(var layerMask in targetLayMasks)
        {
            if(((1 << targetLayerIndex) & layerMask) != 0)
            {
                isLayerValid = true;

                break;
            }
        }

        if(!isLayerValid)
        {
            Debug.LogError($"图层 {layerName} 不在目标图层列表中");
            currentTarget = null;

            return;
        }

        float halfAngle = fanAngle * 0.5f * Mathf.Deg2Rad;
        Vector3 forward = transform.forward;

        int layerMaskIndex = 1 << targetLayerIndex;
        hits = Physics.OverlapSphere(transform.position, foundRadius, layerMaskIndex);

        if(useFanAngle && hits.Length > 0)
        {
            detectedTargets = new List<Collider>();
            foreach (var hit in hits)
            {
                Vector3 toTarget = (hit.transform.position - transform.position).normalized;
                float angle = Mathf.Acos(Vector3.Dot(forward, toTarget));
                if(angle <= halfAngle)
                {
                    detectedTargets.Add(hit);
                }
            }

            hits = detectedTargets.ToArray();
        }

        float minDistance = Mathf.Infinity;
        Transform nearestTransform = null;

        foreach(var hit in hits)
        {
            float distance = Vector3.Distance(transform.position, hit.transform.position);
            if(distance < minDistance)
            {
                minDistance = distance;
                nearestTransform = hit.transform;
            }
        }

        currentTarget = nearestTransform;
    }

    public Transform GetCurrentTarget()
    {
        return currentTarget;
    }

    public void ResetCurrentTarget()
    {
        currentTarget = null;
    }

    public float GetFoundRadius()
    {
        return foundRadius;
    }

    public void SetUseFanAngle(bool useFan)
    {
        useFanAngle = useFan;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // 绘制扇形半径
        Gizmos.DrawWireSphere(transform.position, foundRadius);

        // 绘制扇形边界线
        float halfAngle = fanAngle * 0.5f * Mathf.Deg2Rad;
        Vector3 forward = transform.forward;
        Vector3 leftBoundary = Quaternion.Euler(0, -fanAngle * 0.5f, 0) * forward * foundRadius;
        Vector3 rightBoundary = Quaternion.Euler(0, fanAngle * 0.5f, 0) * forward * foundRadius;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
    }
}
