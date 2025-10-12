using UnityEngine;

public class ColorTrigger : MonoBehaviour
{
    private ColorSwitch colorManager;

    void Start()
    {
        colorManager = FindAnyObjectByType<ColorSwitch>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        string layerName = LayerMask.LayerToName(other.gameObject.layer);

        if (layerName == "smallFish" || layerName == "smallPinkFish")
        {
            LayerColorValues fishColor = other.GetComponent<LayerColorValues>();
            if (fishColor != null)
            {
                colorManager.TryFreeze(gameObject, fishColor.colorHex);
            }
        }
    }
}
