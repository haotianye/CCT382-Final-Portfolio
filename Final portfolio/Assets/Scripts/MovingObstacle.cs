
using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float moveDistance = 4f;
    public float moveSpeed = 1f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float offset =
            Mathf.Sin(Time.time * moveSpeed)
            * moveDistance;

        transform.position =
            startPosition + Vector3.right * offset;
    }
}
