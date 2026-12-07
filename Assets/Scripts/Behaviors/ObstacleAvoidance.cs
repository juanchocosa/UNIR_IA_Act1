using UnityEngine;

public class ObstacleAvoidance : BaseBehavior
{
    public float distance = 3f;

    public override (Vector3 direction, float weight) Execute()
    {
        Vector3 origin = transform.position + Vector3.up * 0.7f;
        Vector3 sum = Vector3.zero;
        float weight = 0f;

        foreach (var c in Physics.OverlapSphere(origin, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            if (c.attachedRigidbody != null) continue;
            Vector3 away = Flat(origin - c.ClosestPoint(origin));
            if (away.sqrMagnitude < 0.0001f) continue;
            float w = 1f - away.magnitude / distance;
            sum += away.normalized * w;
            weight = Mathf.Max(weight, w);
        }

        return (sum.normalized, weight);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        
        if (Character.hovered != character) return;

        Gizmos.color = color;
        Gizmos.DrawWireSphere(transform.position, distance);
    }
}
