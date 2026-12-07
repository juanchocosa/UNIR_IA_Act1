using UnityEngine;

public abstract class BaseBehavior : MonoBehaviour
{
    public float multiplier = 1f;
    public Color color = Color.white;

    protected SteeringMachine machine;
    protected Sight sight;
    protected Character character;

    Vector3 lastDirection;
    float lastWeight;

    protected virtual void Awake()
    {
        machine = GetComponentInParent<SteeringMachine>();
        sight = GetComponentInParent<Sight>();
        character = GetComponentInParent<Character>();
    }

    public (Vector3 direction, float weight) Run()
    {
        var result = enabled ? Execute() : None;
        lastDirection = result.direction;
        lastWeight = result.weight;
        return result;
    }

    public abstract (Vector3 direction, float weight) Execute();

    protected static (Vector3 direction, float weight) None
    {
        get
        {
            return (Vector3.zero, 0f);
        }
    }

    protected static Vector3 Flat(Vector3 v)
    {
        return new Vector3(v.x, 0f, v.z);
    }

    protected virtual void OnDrawGizmos()
    {
        if (lastWeight <= 0f) return;
        Gizmos.color = color;
        Vector3 vector = transform.position + Vector3.up * 0.3f;
        Gizmos.DrawLine(vector, vector + lastDirection * lastWeight * multiplier * 3f);
    }
}
