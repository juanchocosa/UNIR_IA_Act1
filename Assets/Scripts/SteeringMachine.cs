using UnityEngine;

public class SteeringMachine : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float acceleration = 6f;

    BaseBehavior[] behaviors;
    float[] weights;
    float total;
    Rigidbody rb;
    Character character;
    Vector3 finalDirection;

    void Awake()
    {
        behaviors = GetComponentsInChildren<BaseBehavior>();
        weights = new float[behaviors.Length];
        rb = GetComponent<Rigidbody>();
        character = GetComponent<Character>();
    }

    void FixedUpdate()
    {
        Vector3 sum = Vector3.zero;
        total = 0f;

        for (int i = 0; i < behaviors.Length; i++)
        {
            var (direction, weight) = behaviors[i].Run();
            weights[i] = weight * behaviors[i].multiplier;
            sum += direction * weights[i];
            total += weights[i];
        }

        finalDirection = total > 0f ? sum / total : Vector3.zero;
        float speed = character.Running ? runSpeed : walkSpeed;
        Vector3 desired = finalDirection * speed * Mathf.Clamp01(total);
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, desired, acceleration * Time.fixedDeltaTime);

        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        { 
            rb.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

    public string Report()
    {
        string text = "";

        for (int i = 0; i < behaviors.Length; i++)
        {
            float percent = total > 0f ? weights[i] / total * 100f : 0f;
            text += behaviors[i].GetType().Name + ": " + percent.ToString("0") + "%\n";
        }
        return text;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Vector3 from = transform.position + Vector3.up * 0.25f;
        Gizmos.DrawLine(from, from + finalDirection * 2f);
    }
}
