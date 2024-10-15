using UnityEngine;

/// <summary>
/// Represents a segment of the second boss.
/// Tracks the segment's health and destruction state, and handles damage. This is just a simple example template to build off of.
/// </summary>
public class Boss2Segment : MonoBehaviour
{
    // segment state information
    [SerializeField] private Rigidbody2D _segmentRB;
    [SerializeField] private BoxCollider2D _segmentCol;     
    private bool _isDestroyed;
    private int _segmentHealth;

    // accessors
    public bool IsDestroyed { get { return _isDestroyed; } set { _isDestroyed = value; } }
    public Rigidbody2D SegmentRB { get { return _segmentRB; } set { _segmentRB = value; } }
    public BoxCollider2D SegmentCol { get { return _segmentCol; } set { _segmentCol = value; } }
    public int SegmentHealth { get { return _segmentHealth; } set { _segmentHealth = value; } }

    // handles damage to the segment
    public void TakeDamage(int damage)
    {
        if (IsDestroyed) return;

        SegmentHealth -= damage;

        if (SegmentHealth <= 0)
        {
            IsDestroyed = true;
            Destroy(gameObject);
        }
    }
}
