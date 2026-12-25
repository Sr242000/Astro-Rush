using UnityEngine;

public class FinishPlatform : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        SpaceshipController ship = collision.gameObject.GetComponent<SpaceshipController>();
        if (ship != null)
        {
            ship.StartFinishSequence();
        }
    }
}