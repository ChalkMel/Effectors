using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float distance;
    [SerializeField] private Vector2 direction;

    private Rigidbody2D _rb;

    private Vector2 _startPosition;
    private Vector2 _targetPosition;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _startPosition = _rb.position;
        direction = direction.normalized;
        _targetPosition = _startPosition + direction * distance;
    }

    private void FixedUpdate()
    {
        Vector2 currentPos = _rb.position;

        if (Vector2.Distance(currentPos, _targetPosition) < 0.1f)
        {
            direction *= -1;
            _targetPosition = _startPosition + direction * distance;
        }
        _rb.linearVelocity = direction * speed;
    }
}
