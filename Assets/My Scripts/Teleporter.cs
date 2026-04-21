using Unity.FPS.Gameplay;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Vector3 PreviousPosition { get; set; }
    private Portal _portal1;
    private Portal _portal2;
    private Collider _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public void EnterPortal(Portal enterPortal, Portal exitPortal, Collider[] wallColliders)
    {
        _portal1 = enterPortal;
        _portal2 = exitPortal;
        for (int i = 0; i < wallColliders.Length; i++)
        {
            Physics.IgnoreCollision(_collider, wallColliders[i]);
        }
    }

    public void ExitPortal(Collider[] wallColliders)
    {
        for (int i = 0; i < wallColliders.Length; i++)
        {
            Physics.IgnoreCollision(_collider, wallColliders[i], false);
        }
    }

    public void Teleport(Portal portal1, Portal portal2)
    {
        var p1 = portal1.transform;
        var p2 = portal2.transform;

        var cc = GetComponent<CharacterController>();
        var rb = GetComponent<Rigidbody>();
        var projectile = GetComponent<ProjectileStandard>();
        var pcc = GetComponent<PlayerCharacterController>();

        if (cc != null)
        {
            cc.enabled = false;

            // применяем трансформацию
            transform.MirrorPosition(p1.transform, p2.transform);
            transform.MirrorRotation(p1.transform, p2.transform);

            cc.enabled = true;
        }
        else
        {
            // для обычных объектов
            transform.MirrorPosition(p1.transform, p2.transform);
            transform.MirrorRotation(p1.transform, p2.transform);

        }

        if (rb != null)
        {
            rb.linearVelocity = PortalExtensions.TransformDirectionBetweenPortals(rb.linearVelocity, p1.transform, p2.transform);
        }
        if (projectile != null)
        {
            projectile.m_Velocity = PortalExtensions.TransformDirectionBetweenPortals(projectile.m_Velocity, p1.transform, p2.transform);
        }
        if (pcc != null)
        {
            pcc.CharacterVelocity = PortalExtensions.TransformDirectionBetweenPortals(pcc.CharacterVelocity, p1.transform, p2.transform);
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //PreviousPosition = transform.position;
    }
}
