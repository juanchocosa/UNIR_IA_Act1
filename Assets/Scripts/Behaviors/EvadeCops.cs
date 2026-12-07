using UnityEngine;

public class EvadeCops : BaseBehavior
{
    public float maxPrediction = 1f;

    public override (Vector3 direction, float weight) Execute()
    {
        var cop = sight.Closest(c => c.kind == Kind.Cop);

        if (cop == null)
        {
            return None;
        }

        float distance = Vector3.Distance(transform.position, cop.transform.position);
        float prediction = Mathf.Min(maxPrediction, distance / 5f);
        Vector3 future = cop.transform.position + cop.GetComponent<Rigidbody>().linearVelocity * prediction;
        Vector3 away = Flat(transform.position - future);
        Vector3 direction = away.normalized;
        float weight = 1f;

        if (!character.Stole)
        {
            weight = Mathf.Clamp01(1f - distance / sight.radius);
        }

        return (direction, weight);
    }
}
