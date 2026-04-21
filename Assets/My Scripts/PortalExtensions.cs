using UnityEngine;

public static class PortalExtensions
{
    private static readonly Quaternion _halfTurn = Quaternion.Euler(0.0f, 180.0f, 0.0f);

    public static void MirrorPosition(this Transform target, Transform p1, Transform p2)
    {
        Vector3 localPos = p1.InverseTransformPoint(target.position);
        localPos = _halfTurn * localPos;
        target.position = p2.TransformPoint(localPos);
    }

    public static void MirrorRotation(this Transform target, Transform p1, Transform p2)
    {
        Quaternion localRot = Quaternion.Inverse(p1.rotation) * target.rotation;
        localRot = _halfTurn * localRot;
        target.rotation = p2.rotation * localRot;
    }

    public static Vector3 TransformDirectionBetweenPortals(Vector3 dir, Transform p1, Transform p2)
    {
        // в локальные координаты портала
        Vector3 localDir = p1.InverseTransformDirection(dir);

        // поворот на 180° (как в MirrorRotation)
        localDir = _halfTurn * localDir;

        // обратно в мир другого портала
        return p2.TransformDirection(localDir);
    }
}
