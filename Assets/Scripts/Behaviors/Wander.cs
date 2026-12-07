using UnityEngine;

public class Wander : BaseBehavior
{
    public float turn = 120f;
    public float maxAngle = 40f;

    float angle;

    public override (Vector3 direction, float weight) Execute()
    {
        angle = Mathf.Clamp(angle + Random.Range(-turn, turn) * Time.fixedDeltaTime, -maxAngle, maxAngle);
        Vector3 direction = Quaternion.Euler(0f, angle, 0f) * transform.forward;
        float weight = 1f;

        return (direction, weight);
    }
}
