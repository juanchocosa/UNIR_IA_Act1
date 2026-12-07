using UnityEngine;

public class SeekCop : BaseBehavior
{
    public float stopDistance = 2f;

    public override (Vector3 direction, float weight) Execute()
    {
        if (!character.Robbed) return None;

        var cop = sight.Closest(delegate (Character c)
        {
            return c.kind == Kind.Cop;
        });

        if (cop == null)
        {
            return None;
        }

        Vector3 toCop = Flat(cop.transform.position - transform.position);
        Vector3 direction = toCop.normalized;
        float weight = Mathf.Clamp01(toCop.magnitude / stopDistance - 1f);

        return (direction, weight);
    }
}

