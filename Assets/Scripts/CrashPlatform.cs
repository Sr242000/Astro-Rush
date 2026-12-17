using UnityEngine;

public class CrashPlatform : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<SpaceshipController>() != null)
            GameManager.Instance.EndGame();
        //SpaceshipController ship = collision.gameObject.GetComponent<SpaceshipController>();
        //if (ship != null)
        //{
        //GameManager.Instance.EndGame();
        //UIManager.Instance.ShowGameOverScreen();
        //Time.timeScale = 0;
        //// Optionally: add particle or visual effect here
    }
    //}
}
