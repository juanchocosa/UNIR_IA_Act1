using UnityEngine;

public class GoToAlarm : BaseBehavior
{
    public float arriveDistance = 2f;

    public override (Vector3 direction, float weight) Execute()
    {
        if (!character.hasAlarm) return None;
        Vector3 toAlarm = Flat(character.alarm - transform.position);
        if (toAlarm.magnitude < arriveDistance) character.hasAlarm = false;

        return (toAlarm.normalized, 1f);
    }
}
