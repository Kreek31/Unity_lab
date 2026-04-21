using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Portal : MonoBehaviour
{
    [SerializeField] private Portal _other;
    [SerializeField] private Collider[] _wallColliders;
    [SerializeField] private LayerMask _portalMask;
    [SerializeField] private Vector3 _bounds;
    private List<Teleporter> _trackedTravellers = new List<Teleporter>();
    private PortalRenderer _render;

    private void Awake()
    {
        _render = GetComponentInParent<PortalRenderer>();
        var mesh = GetComponent<MeshCollider>().sharedMesh;
        Bounds localBounds = mesh.bounds;

        Vector3 size = Vector3.Scale(localBounds.size, transform.lossyScale);
        _bounds = size * 0.5f;
        _bounds.z = 5f;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, _bounds * 2f);
    }

    public void Render(Camera mainCamera)
    {
        _render.Render(mainCamera, _other.transform);
    }


    void DetectTravellers()
    {
        Collider[] hits = Physics.OverlapBox(
            transform.position,   // центр портала
            _bounds,              // половины размеров
            transform.rotation   // ориентация портала
        );

        _trackedTravellers.Clear();

        foreach (var hit in hits)
        {
            var traveller = hit.GetComponentInParent<Teleporter>();
            if (traveller != null)
            {
                _trackedTravellers.Add(traveller);
            }
        }
    }

    void ProcessTravellers()
    {
        for (int i = 0; i < _trackedTravellers.Count; i++)
        {
            var _enteredObject = _trackedTravellers[i];
            Vector3 relativePosition = transform.InverseTransformPoint(_enteredObject.transform.position);
            if (_enteredObject.gameObject.name == "Player")
            {
                Debug.Log("relativePosition.z = " + relativePosition.z);
            }
            if (relativePosition.z > 0.0f)
            {
                Debug.Log("Teleported from " + this.name + "to " + _other.name);
                _enteredObject.Teleport(this, _other);
            }
        }
    }

    private void Update()
    {
        DetectTravellers();
        ProcessTravellers();
    }
}
