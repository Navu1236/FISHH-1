using UnityEngine;
using Unity.Cinemachine;

public class ShapeShift : MonoBehaviour
{
    [Header("Creature Settings")]
    public GameObject defaultCreature;
    public GameObject currentCreature;
    public GameObject smallFishPrefab;
    public GameObject swordFishPrefab;
    public GameObject pinkFishPrefab;

    [Header("Camera & Timer")]
    public CinemachineCamera virtualCamera;
    public Timer timer;
    public GameObject TimerObject;
    [SerializeField] AudioClip shapeShiftFX;
    [SerializeField] AudioClip revertBackFX;

    private bool isShifted = false;

    void Update()
    {
        if (GlobalShiftIndicator.Instance.canShift && Input.GetKeyDown(KeyCode.E))
        {
            string creatureTag = GlobalShiftIndicator.Instance.Creature;
            Vector3 spawnPos = currentCreature.transform.position;

            if (creatureTag == "SmallFish")
            {
                ShiftToCreature(smallFishPrefab, spawnPos);
                timer.remainingTime = 10;
            }
            else if (creatureTag == "SwordFish")
            {
                ShiftToCreature(swordFishPrefab, spawnPos);
                timer.remainingTime = 5;
            }
            else if (creatureTag == "SmallPinkFish")
            {
                ShiftToCreature(pinkFishPrefab, spawnPos);
                timer.remainingTime = 10;
            }
        }

        if (isShifted && timer.remainingTime <= 0)
        {
            RevertToDefault();
        }
    }

    void ShiftToCreature(GameObject prefab, Vector3 spawnPosition)
    {
        SoundFXManager.instance.PlaySoundFXClip(shapeShiftFX, transform, 1f);
        if (currentCreature != null)
            Destroy(currentCreature);

        GameObject newCreature = Instantiate(prefab, spawnPosition, Quaternion.identity);
        TimerObject.SetActive(true);

        isShifted = true;

        if (virtualCamera != null)
        {
            virtualCamera.Follow = newCreature.transform;
            virtualCamera.LookAt = newCreature.transform;
        }

        currentCreature = newCreature;
    }

    void RevertToDefault()
    {
        SoundFXManager.instance.PlaySoundFXClip(revertBackFX, transform, 1f);
        if (currentCreature != null)
        {
            Vector3 revertPos = currentCreature.transform.position;
            Destroy(currentCreature);

            GameObject reverted = Instantiate(defaultCreature, revertPos, Quaternion.identity);

            if (virtualCamera != null)
            {
                virtualCamera.Follow = reverted.transform;
                virtualCamera.LookAt = reverted.transform;
            }

            currentCreature = reverted;
        }

        TimerObject.SetActive(false);
        isShifted = false;
    }
}