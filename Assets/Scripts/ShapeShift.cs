using UnityEngine;
using Unity.Cinemachine;

public class ShapeShift : MonoBehaviour
{
    public ShiftIndicator shiftIndicator;
    public GameObject defaultCreature;
    public GameObject currentCreature;
    public CinemachineCamera virtualCamera;
    public GameObject smallFishPrefab;

    void Update()
    {
        if (shiftIndicator.canShift && Input.GetKeyDown(KeyCode.E))
        {
            Vector3 spawnPos = currentCreature.transform.position;
            string creatureTag = shiftIndicator.Creature;

            if (creatureTag == "SmallFish")
            {
                ShiftToCreature(smallFishPrefab, spawnPos);
            }
        }
    }

    void ShiftToCreature(GameObject prefab, Vector3 spawnPosition)
    {
        if (currentCreature != null)
        {
            Destroy(currentCreature);
        }

        GameObject newCreature = Instantiate(prefab, spawnPosition, Quaternion.identity);

        if (virtualCamera != null)
        {
            virtualCamera.Follow = newCreature.transform;
            virtualCamera.LookAt = newCreature.transform;
        }

        currentCreature = newCreature;
    }
}
