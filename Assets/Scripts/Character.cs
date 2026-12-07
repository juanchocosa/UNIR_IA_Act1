using UnityEngine;

public enum Kind { Citizen, Thief, Cop }

public class Character : MonoBehaviour
{
    public static Character hovered;

    public Kind kind;
    public float stealDuration = 10f;
    public float hearingRadius = 15f;
    public Character robbedBy;
    public float stealTime = -100f;
    public bool hasAlarm;
    public Vector3 alarm;

    Sight sight;

    public bool Stole
    {
        get
        {
            return kind == Kind.Thief && Time.time - stealTime < stealDuration;
        }
    }

    public bool Robbed
    {
        get
        {
            return robbedBy != null && robbedBy.Stole;
        }
    }

    public bool Running
    {
        get
        {
            return Stole || Robbed || (kind == Kind.Cop && (hasAlarm || sight.Closest(c => c.Stole) != null));
        }
    }

    void Awake()
    {
        sight = GetComponent<Sight>();
    }

    void OnCollisionEnter(Collision collision)
    {
        var other = collision.collider.GetComponent<Character>();
        
        if (other == null) return;
        
        if (kind == Kind.Thief && !Stole && other.kind == Kind.Citizen && !other.Robbed && sight.Closest(c => c.kind == Kind.Cop) == null)
        {
            Steal(other);
        }

        if (kind == Kind.Cop && other.Stole)
        {
            other.stealTime = -100f;
            hasAlarm = false;
        }
    }

    void Steal(Character victim)
    {
        stealTime = Time.time;
        victim.robbedBy = this;
        
        foreach (var c in Physics.OverlapSphere(victim.transform.position, hearingRadius))
        {
            var cop = c.GetComponent<Character>();
            if (cop == null || cop.kind != Kind.Cop) continue;
            cop.hasAlarm = true;
            cop.alarm = transform.position;
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        
        Vector3 head = transform.position + Vector3.up * 2f;
        
        if (Stole) 
        { 
            Gizmos.color = Color.red; Gizmos.DrawSphere(head, 0.3f); 
        }
        
        if (Robbed)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(head, 0.3f);
            Gizmos.DrawLine(head, robbedBy.transform.position + Vector3.up * 2f);
            if (Time.time - robbedBy.stealTime < 1f) Gizmos.DrawWireSphere(transform.position, hearingRadius);
        }
        
        if (hasAlarm) 
        { 
            Gizmos.color = Color.blue; Gizmos.DrawLine(transform.position, alarm); 
            Gizmos.DrawWireSphere(alarm, 1f); 
        }
    }
}
