using UnityEngine;

public class PursueThief : BaseBehavior
{
    public float maxPrediction = 1f;

    public override (Vector3 direction, float weight) Execute()
    {
        var thief = sight.Closest(delegate (Character c)
        {
            return c.Stole;
        });

        if (thief == null) return None;
        character.hasAlarm = false;
        float distance = Vector3.Distance(transform.position, thief.transform.position);
        float prediction = Mathf.Min(maxPrediction, distance / 5f);
        Vector3 future = thief.transform.position + thief.GetComponent<Rigidbody>().linearVelocity * prediction;
        Vector3 direction = Flat(future - transform.position).normalized;
        float weight = 1f;

        return (direction, weight);
    }
}
