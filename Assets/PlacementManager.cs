using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    // Reference to the Prefab
    public GameObject objectToPlacePrefab;

    // Reference to where the object should be spawned
    public Transform placementPoint;

    // Distance in front of the player
    public float placementDistance = 3f;

    void Update()
    {
        // Check for player input (by pressing the 'E' key)
        if (Input.GetKeyDown(KeyCode.E))
        {
            PlaceObject();
        }
    }

    void PlaceObject()
    {
        // Calculate the position in front of the player
        Vector3 spawnPosition = transform.position + transform.forward * placementDistance;

        // Instantiate
        Instantiate(objectToPlacePrefab, spawnPosition, Quaternion.identity);
    }
}

