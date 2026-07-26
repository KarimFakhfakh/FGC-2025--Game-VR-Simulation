using UnityEngine;

public class EcosystemZone : MonoBehaviour
{
    public enum EcosystemType { Freshwater, Marine, Terrestrial }
    public EcosystemType zoneType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BiodiversityUnit"))
        {
            GameManager.Instance.AddBiodiversity(zoneType);
            Destroy(other.gameObject);
        }
    }
}