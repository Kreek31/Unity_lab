using UnityEngine;

public class AddImpulse : MonoBehaviour
{
    public float force = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.GetComponent<Rigidbody>().AddForce(transform.rotation * Vector3.forward * force, ForceMode.Impulse);
    }
}
