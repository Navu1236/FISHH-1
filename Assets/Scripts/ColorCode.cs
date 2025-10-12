using UnityEngine;

public class LayerColorValues : MonoBehaviour
{
    public string colorHex = "#ffffff"; // visible in inspector for debug

    void Start()
    {
        string layerName = LayerMask.LayerToName(gameObject.layer);

        if (layerName == "smallFish")
            colorHex = "#a96307";
        
        else if(layerName == "smallPinkFish")
        {
            colorHex = "#a62191";
        }

        Debug.Log("Layer: " + layerName + " | Color: " + colorHex);
    }
}