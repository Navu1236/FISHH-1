using UnityEngine;

public class ShiftIndicator : MonoBehaviour
{
    public GameObject targetUI;
    public bool canShift = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Npc"))
        {
            if (targetUI != null)
            {
                targetUI.SetActive(true);
            }
            canShift = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Npc"))
        {
            if (targetUI != null)
            {
                targetUI.SetActive(false);
            }
            canShift = false;
        }
    }
}
