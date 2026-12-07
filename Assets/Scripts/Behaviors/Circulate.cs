using UnityEngine;

public class Circulate : BaseBehavior
{
    public Vector3 center = Vector3.zero;

    float sense;

    void Start()
    {
        sense = Random.value < 0.5f ? 1f : -1f;
    }

    public override (Vector3 direction, float weight) Execute()
    {
        Vector3 toCenter = Flat(center - transform.position);
        return (Vector3.Cross(Vector3.up, toCenter).normalized * sense, 1f);
    }
}
