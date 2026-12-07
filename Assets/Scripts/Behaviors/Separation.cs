using UnityEngine;

public class Separation : BaseBehavior
{
    public float distance = 2f;

    public override (Vector3 direction, float weight) Execute()
    {
        Vector3 sum = Vector3.zero;
        float weight = 0f;

        foreach (var other in sight.objectsOnSight)
        {
            Vector3 away = Flat(transform.position - other.transform.position);
            float w = 1f - away.magnitude / distance;
            if (w <= 0f) continue;
            sum += away.normalized * w;
            weight = Mathf.Max(weight, w);
        }
        return (sum.normalized, weight);
    }
}
