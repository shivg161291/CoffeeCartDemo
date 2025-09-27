using UnityEngine;

public class Cup : MonoBehaviour
{
    public Transform CupParent_Player;
    public Transform CupParent_Machine;
    private void OnTriggerStay(Collider other)
    {
        PlayerController playerController = other.GetComponent<PlayerController>();
        if (playerController == null)
        {
            return;
        }
        if (playerController.isCupPicked || CupParent_Machine.childCount == 0)
        {
            UIManager.Instance.HideInteract();
            return;
        }
        if (!other.CompareTag("Player")) return;

        UIManager.Instance.ShowInteract(() =>
        {
            PlayerController playerController = other.GetComponent<PlayerController>();
            if (playerController != null)
            {
                if (playerController.isCupPicked) return;
                playerController.isCupPicked = true;
            }
            
            Transform cupTransform = CupParent_Machine.GetChild(0);
            cupTransform.SetParent(CupParent_Player);
            cupTransform.localPosition = Vector3.zero;
            cupTransform.localRotation = Quaternion.identity;
            cupTransform.localScale = Vector3.one;
        }, "Pick Coffee Cup");
    }
    

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance.HideInteract();
        }
    }
}
