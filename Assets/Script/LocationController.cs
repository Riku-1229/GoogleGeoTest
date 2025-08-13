using System.Collections;
using UnityEngine;

public class LocationController : MonoBehaviour
{
    private IEnumerator StartLocationService()
    {
        // First, check if user has location service enabled
        if (!Input.location.isEnabledByUser)
        {
            Debug.Log("Location services not enabled by user.");
            yield break;
        }

        // Start service and check for initialization failure
        Input.location.Start();
        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait < 1)
        {
            Debug.Log("Timed out");
            yield break;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.Log("Unable to determine device location.");
            yield break;
        }
        else
        {
            // Location services started. You can now access data.
            Debug.Log("Location service started successfully.");
            Debug.Log("Latitude: " + Input.location.lastData.latitude);
            Debug.Log("Longitude: " + Input.location.lastData.longitude);
        }
    }

    public void OnEnable()
    {
        StartCoroutine(StartLocationService());
    }

    public void OnDisable()
    {
        Input.location.Stop();
    }
}