using System.Collections.Generic;
using UnityEngine;

public class HurtboxDetector : MonoBehaviour
{
    [Header("Filtering")]
    [SerializeField] private List<string> _ignoredTags = new List<string>();

    // Maintains the exact order of entrance (Index 0 = oldest/first)
    private readonly List<Hurtbox> _orderedHurtboxes = new List<Hurtbox>();

    // Prevents duplicates in O(1) time without iterating through the list
    private readonly HashSet<Hurtbox> _lookupSet = new HashSet<Hurtbox>();

    // Replaces FirstHurtboxDetector.ActiveHurtbox (always gets the oldest active target)
    public Hurtbox ActiveHurtbox => _orderedHurtboxes.Count > 0 ? _orderedHurtboxes[0] : null;

    // Replaces MultipleHurtboxDetector.ActiveHurtboxes (exposes the ordered list)
    public IReadOnlyList<Hurtbox> ActiveHurtboxes => _orderedHurtboxes;

    private void Start()
    {
        gameObject.layer = 7;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (HasIgnoredTag(other)) return;

        if (other.TryGetComponent(out Hurtbox hurtbox))
        {
            if (_lookupSet.Add(hurtbox))
            {
                _orderedHurtboxes.Add(hurtbox);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Hurtbox hurtbox))
        {
            RemoveHurtbox(hurtbox);
        }
    }

    private void FixedUpdate()
    {
        // Iterate backwards so we can safely remove null or disabled enemies
        for (int i = _orderedHurtboxes.Count - 1; i >= 0; i--)
        {
            Hurtbox h = _orderedHurtboxes[i];

            if (h == null || !h.gameObject.activeInHierarchy)
            {
                _orderedHurtboxes.RemoveAt(i);
                _lookupSet.Remove(h);
            }
        }
    }

    public Hurtbox PopFirst()
    {
        if (_orderedHurtboxes.Count == 0) return null;

        Hurtbox first = _orderedHurtboxes[0];
        _orderedHurtboxes.RemoveAt(0);
        _lookupSet.Remove(first);

        return first;
    }

    public bool RemoveHurtbox(Hurtbox hurtbox)
    {
        if (hurtbox != null && _lookupSet.Remove(hurtbox))
        {
            _orderedHurtboxes.Remove(hurtbox);
            return true;
        }
        return false;
    }

    private bool HasIgnoredTag(Collider other)
    {
        for (int i = 0; i < _ignoredTags.Count; i++)
        {
            string ignoredTag = _ignoredTags[i];
            if (!string.IsNullOrEmpty(ignoredTag) && other.CompareTag(ignoredTag))
            {
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        if (TryGetComponent<SphereCollider>(out var sphereCollider))
        {
            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(transform.position, sphereCollider.radius);
        }
    }
}
