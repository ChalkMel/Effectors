using Unity.VisualScripting;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private Sprite explosionSprite;
    [SerializeField] private float duration;
    [SerializeField] private float force; 
    [SerializeField] private float radius; 
    [SerializeField] private LayerMask affectedLayers;  

    private PointEffector2D _pe;
    private CircleCollider2D _cl;
    private SpriteRenderer _sr;
    private Rigidbody2D _rb;

    private void Awake()
    {
       _pe = GetComponent<PointEffector2D>();
       _cl = GetComponent<CircleCollider2D>();
       _sr = GetComponent<SpriteRenderer>();
       _rb = GetComponent<Rigidbody2D>();
    }

     private void OnTriggerEnter2D(Collider2D collision)
     {
        _pe.forceMagnitude = force;
        _cl.radius = radius;
        _pe.colliderMask = affectedLayers;
        _sr.sprite = explosionSprite;
        _rb.bodyType = RigidbodyType2D.Static;
        gameObject.SetActive(true);
        Invoke("Deactivate", duration);
     }
     private void Deactivate()
     {
        gameObject.SetActive(false);
     }
}

