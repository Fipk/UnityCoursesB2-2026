using UnityEngine;

public class MyTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
                Debug.Log("Player entered the trigger!");
        }
        
    }
}
