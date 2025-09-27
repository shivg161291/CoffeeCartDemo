using System.Collections;
using UnityEngine;

public class CoffeeMachine : MonoBehaviour
{
    public Transform cupSpawnPoint;
    public float processTime = 2.0f;
    public GameObject cupPrefab;

    private bool isProcessing = false;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        if (!isProcessing && player.HasBag())
        {
            UIManager.Instance.ShowInteract(() =>
            {
                var bag = player.PopOneBag();
                Destroy(bag);
                StartCoroutine(ProcessCoffee());
            },"Process Beans");
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance.HideInteract();
        }
    }

    IEnumerator ProcessCoffee()
    {
        isProcessing = true;
        UIManager.Instance.ShowProcessingBeansPanel();
        yield return new WaitForSeconds(processTime);
        SpawnCup();
        isProcessing = false;
        UIManager.Instance.HideProcessingBeansPanel();
    }

    void SpawnCup()
    {
        var cup = Instantiate(cupPrefab,cupSpawnPoint);
        cup.transform.localPosition= Vector3.zero;
        cup.transform.localScale = Vector3.one;
        // optional: small pop animation
    }
}
