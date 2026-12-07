using UnityEngine;

public class FleeRobber : BaseBehavior
{
    public override (Vector3 direction, float weight) Execute()
    {
        if (!character.Robbed) return None;

        if (!sight.objectsOnSight.Contains(character.robbedBy)) return None;

        Vector3 away = Flat(transform.position - character.robbedBy.transform.position);
        Vector3 direction = away.normalized;
        float weight = Mathf.Clamp01(1f - away.magnitude / sight.radius);

        return (direction, weight);
    }
}
