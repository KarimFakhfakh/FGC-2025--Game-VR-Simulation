using UnityEngine;

public class BiodiversityUnitManager : MonoBehaviour
{
    [SerializeField] private Rigidbody Rb;
    private bool IsGhost;

    public void Init(Vector3 velocity, bool isGhost)
    {
        IsGhost = isGhost;
        Rb.velocity = Vector3.zero;
        Rb.angularVelocity = Vector3.zero;
        Rb.AddForce(velocity, ForceMode.Impulse);
    }
}
