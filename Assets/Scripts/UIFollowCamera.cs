using UnityEngine;
using UnityEngine.UI;

public class UIFollowPlayer : MonoBehaviour
{
    public Transform player;          
    public Vector3 offset = new Vector3(0, 2f, 0); // raise button above head
    public RectTransform uiButton;    
    public Camera cam;                

    void Update()
    {
        if (player == null || uiButton == null || cam == null) return;

        // Convert world position to screen point
        Vector3 screenPos = cam.WorldToScreenPoint(player.position + offset);

        // Only show if player is in front of camera
        if (screenPos.z > 0)
        {
            uiButton.gameObject.SetActive(true);
            uiButton.position = screenPos;
        }
        else
        {
            uiButton.gameObject.SetActive(false);
        }
    }
}
