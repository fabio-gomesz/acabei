using UnityEngine;
using System.Collections;

public class NpcPatrol : MonoBehaviour
{
    public Vector2[] patrolPoints;

    private int currentPatrolIndex;
    public Vector2 target;

    public float speed = 2f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = patrolPoints[currentPatrolIndex];

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = ((Vector3)target - transform.position).normalized;
        rb.linearVelocity = direction * speed;

        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            SetPatrolPoint();
        }

    }

    private void SetPatrolPoint()
    {
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }
}
