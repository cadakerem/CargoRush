using UnityEngine;

public class House : MonoBehaviour
{
    public PackageThrower thrower;

    void Start()
    {
        if (thrower == null)
        {
            thrower = FindAnyObjectByType<PackageThrower>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Package"))
        {
            thrower.AddPackage();
            Destroy(other.gameObject);
        }
    }
}