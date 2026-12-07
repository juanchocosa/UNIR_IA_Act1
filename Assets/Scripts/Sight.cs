using System;
using System.Collections.Generic;
using UnityEngine;

public class Sight : MonoBehaviour
{
    public float radius = 8f;
    public List<Character> objectsOnSight = new List<Character>();

    void FixedUpdate()
    {
        objectsOnSight.Clear();

        foreach (var c in Physics.OverlapSphere(transform.position, radius))
        {
            var character = c.GetComponent<Character>();
            if (character != null && character.gameObject != gameObject)
            { 
                objectsOnSight.Add(character);
            }
        }
    }

    public Character Closest(Predicate<Character> match)
    {
        Character best = null;
        float bestDistance = float.MaxValue;
        
        foreach (var c in objectsOnSight)
        {
            float d = Vector3.Distance(transform.position, c.transform.position);
            if (match(c) && d < bestDistance) { best = c; bestDistance = d; }
        }

        return best;
    }

    void OnDrawGizmos()
    {
        var character = GetComponent<Character>();
        if (character.kind == Kind.Citizen && Character.hovered != character) return;

        Gizmos.color = character.kind == Kind.Cop ? Color.blue : Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
