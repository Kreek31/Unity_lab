using UnityEngine;

public static class CalculateColliderExtension
{
    public static float GetColliderRadius(Collider col)
    {
        if (col is SphereCollider sphere)
        {
            // Радиус с учётом масштаба объекта
            return sphere.radius * Mathf.Max(col.transform.lossyScale.x, col.transform.lossyScale.y, col.transform.lossyScale.z);
        }
        else if (col is CapsuleCollider capsule)
        {
            // Берём максимум между половиной высоты и радиусом
            float scaledRadius = capsule.radius * Mathf.Max(col.transform.lossyScale.x, col.transform.lossyScale.z);
            float scaledHeight = capsule.height * 0.5f * col.transform.lossyScale.y;
            return Mathf.Max(scaledRadius, scaledHeight);
        }
        else if (col is BoxCollider box)
        {
            // Половина диагонали бокса
            Vector3 size = Vector3.Scale(box.size, col.transform.lossyScale);
            return size.magnitude * 0.5f;
        }
        else
        {
            // Дефолтный радиус для прочих коллайдеров
            return 0.5f;
        }
    }
}
