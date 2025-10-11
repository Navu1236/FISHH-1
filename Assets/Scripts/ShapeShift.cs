using UnityEngine;

public class ShapeShift : MonoBehaviour{
    public ShiftIndicator shiftIndicator;  
    void Start(){
        
    }

    void Update(){
        if (shiftIndicator.canShift)
        {
            Debug.Log("Can shift");
        }
    }
}
