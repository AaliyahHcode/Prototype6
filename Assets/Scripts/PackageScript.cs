using UnityEngine;

public class PackageScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player collected the package!");
            TimeLoopManager.Instance.PickupThePackage(); //let the manager know that the package was collected
            gameObject.SetActive(false); //hide till next loop
        }
    }
}
