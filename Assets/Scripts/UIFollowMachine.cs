using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIFollowMachine : MonoBehaviour
{
    public Transform machine;          
    public Vector3 offset = new Vector3(0, 2f, 0); // raise button above head
    public RectTransform text;   
    public Camera cam;                

    void OnEnable()
    {
        if (machine == null || text == null || cam == null) return;

        // Convert world position to screen point
        Vector3 screenPos = cam.WorldToScreenPoint(machine.position + offset);

        // Only show if player is in front of camera
        if (screenPos.z > 0)
        {
            text.gameObject.SetActive(true);
            text.position = screenPos;
        }
        else
        {
            text.gameObject.SetActive(false);
        }
    }
}
