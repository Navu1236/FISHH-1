using UnityEngine;
using System.Collections.Generic;

public class GlobalShiftIndicator : MonoBehaviour
{
    public static GlobalShiftIndicator Instance { get; private set; }

    [Header("UI Settings")]
    public GameObject targetUI;

    [Header("Status")]
    public bool canShift { get; private set; } = false;
    public string Creature { get; private set; } = "";

    private List<GameObject> blobTriggers = new List<GameObject>();
    private List<GameObject> npcs = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        blobTriggers.Clear();
        npcs.Clear();

        foreach (GameObject obj in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (!obj.activeInHierarchy) continue;

            int layer = obj.layer;
            if (layer == LayerMask.NameToLayer("blobTrigger"))
                blobTriggers.Add(obj);
            else if (layer == LayerMask.NameToLayer("Npc"))
                npcs.Add(obj);
        }

        bool isColliding = false;
        string foundTag = "";

        foreach (GameObject trigger in blobTriggers)
        {
            Collider2D triggerCol = trigger.GetComponent<Collider2D>();
            if (triggerCol == null) continue;

            foreach (GameObject npc in npcs)
            {
                Collider2D npcCol = npc.GetComponent<Collider2D>();
                if (npcCol == null) continue;

                if (triggerCol.IsTouching(npcCol))
                {
                    isColliding = true;
                    foundTag = npc.tag;
                    break;
                }
            }

            if (isColliding) break;
        }

        if (isColliding && !canShift)
        {
            canShift = true;
            Creature = foundTag;
            targetUI?.SetActive(true);
        }
        else if (!isColliding && canShift)
        {
            canShift = false;
            Creature = "";
            targetUI?.SetActive(false);
        }
    }
}