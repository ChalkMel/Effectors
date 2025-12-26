using UnityEngine;

public class Drag : MonoBehaviour
{
    [SerializeField] private float force;

    private CircleCollider2D _cl;
    private PointEffector2D _pe;

    private void Awake()
    {
        _pe = GetComponent<PointEffector2D>();
        _pe.forceMagnitude = force * -1;
        _cl = GetComponent<CircleCollider2D>();
        _cl.enabled = false;
    }

    private void OnMouseDown()
    {
        _cl.enabled = true;
    }

    private void OnMouseUp()
    {
        _cl.enabled = false;
    }

    private void Update()
    {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 10; 
            transform.position = Camera.main.ScreenToWorldPoint(mousePos);
    }
}