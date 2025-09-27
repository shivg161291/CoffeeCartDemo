using UnityEngine;

public class ResourceArea : MonoBehaviour
{
    public GameObject beanBagPrefab;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
       
        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        UIManager.Instance.ShowInteract(() =>
        {
            player.TryPickupBean(beanBagPrefab);
        }, player.CanPickBeanBag()? "Pick Bean Bag":"Storage Full");
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance.HideInteract();
        }
    }
    void TryGiveBean(PlayerController player)
    {
        bool ok = player.TryPickupBean(beanBagPrefab);
        if (ok)
        {
            // play pick sound / VFX
        }
        else
        {
            //can't carry more
        }
    }
}
