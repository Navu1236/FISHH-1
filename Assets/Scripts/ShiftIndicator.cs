using UnityEngine;

public class ShiftIndicator : MonoBehaviour
{
    public GameObject targetUI;
    public bool canShift = false;
    public string Creature;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Npc"))
        {
            if (targetUI != null)
            {
                targetUI.SetActive(true);
            }
            canShift = true;
            Creature = other.gameObject.tag;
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
