using UnityEngine;

public class PlatformMovile : MonoBehaviour
{
    [Header("Waypoints Configuration")]
    [SerializeField] private Transform[] pointsSpawn;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waypointThreshold = 0.1f;

    private int _currentWaypointIndex = 0;
    private bool _isMoving = false;
    private bool _movingForward = true;
    private Vector3 _targetPosition;

    private void Start()
    {
        if (pointsSpawn != null && pointsSpawn.Length > 0)
        {
            _targetPosition = pointsSpawn[_currentWaypointIndex].position;
            transform.position = _targetPosition;
        }
        else
        {
            Debug.LogWarning("PlatformMovile: No waypoints assigned!");
        }
    }

    private void Update()
    {
        if (_isMoving && pointsSpawn != null && pointsSpawn.Length > 0)
        {
            MovePlatform();
        }
    }

    private void MovePlatform()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            _targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, _targetPosition) < waypointThreshold)
        {
            UpdateWaypoint();
        }
    }

    private void UpdateWaypoint()
    {
        if (_movingForward)
        {
            _currentWaypointIndex++;

            if (_currentWaypointIndex >= pointsSpawn.Length)
            {
                _currentWaypointIndex = pointsSpawn.Length - 2;
                _movingForward = false;
            }
        }
        else
        {
            _currentWaypointIndex--;

            if (_currentWaypointIndex < 0)
            {
                _currentWaypointIndex = 1;
                _movingForward = true;
            }
        }

        if (_currentWaypointIndex >= 0 && _currentWaypointIndex < pointsSpawn.Length)
        {
            _targetPosition = pointsSpawn[_currentWaypointIndex].position;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>() != null)
        {
            _isMoving = true;

            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>() != null)
        {
            collision.transform.SetParent(null);
        }
    }

    private void OnDrawGizmos()
    {
        if (pointsSpawn != null && pointsSpawn.Length > 1)
        {
            Gizmos.color = Color.yellow;

            for (int i = 0; i < pointsSpawn.Length - 1; i++)
            {
                if (pointsSpawn[i] != null && pointsSpawn[i + 1] != null)
                {
                    Gizmos.DrawLine(pointsSpawn[i].position, pointsSpawn[i + 1].position);
                    Gizmos.DrawWireSphere(pointsSpawn[i].position, 0.3f);
                }
            }

            if (pointsSpawn[pointsSpawn.Length - 1] != null)
            {
                Gizmos.DrawWireSphere(pointsSpawn[pointsSpawn.Length - 1].position, 0.3f);
            }
        }
    }
}
