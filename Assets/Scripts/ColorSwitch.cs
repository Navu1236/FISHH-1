using UnityEngine;
using System.Collections.Generic;

public class ColorSwitch : MonoBehaviour
{
    public GameObject color1;
    public GameObject color2;
    public GameObject color3;
    public float switchInterval = 2f;

    [Header("Door Settings")]
    public Transform door;        // assign your square door here
    public float doorSpeed = 2f;  // how fast it moves up
    public float doorMaxY = 5f;   // max Y position

    private float timer = 0f;
    private bool freeze1 = false;
    private bool freeze2 = false;
    private bool freeze3 = false;
    private bool allLocked = false;

    private SpriteRenderer sr1;
    private SpriteRenderer sr2;
    private SpriteRenderer sr3;

    void Start()
    {
        sr1 = color1.GetComponent<SpriteRenderer>();
        sr2 = color2.GetComponent<SpriteRenderer>();
        sr3 = color3.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= switchInterval)
        {
            SwitchColors();
            timer = 0f;
        }

        AutoFreezeLast();

        if (!allLocked && freeze1 && freeze2 && freeze3)
        {
            allLocked = true;
            Debug.Log("All colors locked! Door opening...");
        }

        if (allLocked && door != null)
        {
            // move door up smoothly until max Y
            Vector3 pos = door.position;
            pos.y = Mathf.MoveTowards(pos.y, doorMaxY, doorSpeed * Time.deltaTime);
            door.position = pos;
        }
    }

    void SwitchColors()
    {
        List<SpriteRenderer> active = new List<SpriteRenderer>();
        if (!freeze1) active.Add(sr1);
        if (!freeze2) active.Add(sr2);
        if (!freeze3) active.Add(sr3);

        if (active.Count < 2) return;

        List<Color> colors = new List<Color>();
        foreach (var sr in active)
            colors.Add(sr.color);

        Color last = colors[colors.Count - 1];
        for (int i = colors.Count - 1; i > 0; i--)
            colors[i] = colors[i - 1];
        colors[0] = last;

        for (int i = 0; i < active.Count; i++)
            active[i].color = colors[i];
    }

    public void TryFreeze(GameObject colorObj, string hex)
    {
        string colorHex = "#" + ColorUtility.ToHtmlStringRGB(colorObj.GetComponent<SpriteRenderer>().color);

        if (colorHex.ToLower() == hex.ToLower())
        {
            if (colorObj == color1) freeze1 = true;
            if (colorObj == color2) freeze2 = true;
            if (colorObj == color3) freeze3 = true;

            Debug.Log(colorObj.name + " frozen with color: " + colorHex);
        }
    }

    void AutoFreezeLast()
    {
        if ((freeze1 && freeze2 && !freeze3)) freeze3 = true;
        if ((freeze1 && !freeze2 && freeze3)) freeze2 = true;
        if ((!freeze1 && freeze2 && freeze3)) freeze1 = true;
    }
}
