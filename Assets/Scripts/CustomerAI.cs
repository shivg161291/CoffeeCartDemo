using System.Collections;
using UnityEngine;

public class CustomerAI : MonoBehaviour
{
    private bool waiting = true;
    private GameObject heldCup = null;
    public Transform CupParent;
    public Cup cup;
    private void OnTriggerEnter(Collider other)
    {
        if (!waiting) return;
       
        // Check if colliding object is a cup (or child of player holding cup)
        if (CupParent.childCount > 0)
        {
            heldCup = CupParent.GetChild(0).gameObject;
            if (heldCup != null)
            {
                
                UIManager.Instance.ShowInteract(() =>
                {
                    AcceptCup(heldCup,other);
                }, "Deliver Cup");

            }
        }
    }

    void AcceptCup(GameObject cupObj,Collider player)
    {
        waiting = false;
        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.isCupPicked = false;
        }
        // remove cup
        Destroy(cupObj);
        // call GameManager to reward and fly coins
        GameManager.Instance.AddScore(10);
        // vanish customer 
        StartCoroutine(DisappearAndRespawn());
    }

    IEnumerator DisappearAndRespawn()
    {
        // destroy or disable
        UIManager.Instance.HideInteract();
       GameManager.Instance.customerPrefab.GetComponent<MeshRenderer>().enabled = false;
        // short delay to show coin effect
        yield return new WaitForSeconds(2.0f);
        
       
        // spawn new customer via GameManager
        GameManager.Instance.SpawnCustomer();
        waiting = true;
    }
}
