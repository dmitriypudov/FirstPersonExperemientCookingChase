using UnityEngine;

public class SpeedBoostTester : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("SpeedBoostTester: OnTriggerEnter сработал! Объект: " + other.name);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(
            "SpeedBoostTester: OnCollisionEnter сработал! Объект: " + collision.gameObject.name
        );
    }
}
