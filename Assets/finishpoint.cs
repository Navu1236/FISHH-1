using UnityEngine;

public class finishpoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Blob") || collision.CompareTag("CSmallFIsh"))
        {
            //complete
            Scene_controller.instance.NextLevel(); 
        }
    }
}
