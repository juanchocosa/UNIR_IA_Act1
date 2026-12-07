using UnityEngine;

public class SeekVictim : BaseBehavior
{
    public override (Vector3 direction, float weight) Execute()
    {
        if (character.Stole) return None;

        var cop = sight.Closest(delegate (Character c)
        {
            return c.kind == Kind.Cop;
        });

        if (cop != null)
        {
            return None;
        }

        var victim = sight.Closest(delegate (Character c)
        {
            return c.kind == Kind.Citizen && !c.Robbed;
        });

        if (victim == null)
        {
            return None;
        }

        Vector3 direction = Flat(victim.transform.position - transform.position).normalized;
        float weight = 1f;

        return (direction, weight);
    }
}

