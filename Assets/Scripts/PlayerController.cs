using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float stopDistance = 0.1f;
    public float rotationSpeed = 10f;
    public LayerMask groundMask;
    public float moveSpeed = 4f;
    public Vector2 areaMin = new Vector2(-5, -5);
    public Vector2 areaMax = new Vector2(5, 5);
    public bool isCupPicked = false;
    
    [Header("Stacking")]
    public Transform stackAnchor; 
    public GameObject beanBagPrefab;
    public int maxStack = 3;
    public List<GameObject> stacked = new List<GameObject>();
    public List<GameObject> ResourceBeans = new List<GameObject>();

    private CharacterController cc;
    private Vector3 targetPos;
    private bool hasTarget = false;
    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
      //  Move();
        HandleTouch();

        if (hasTarget)
        {
            MoveToTarget();
        }
    }
    void HandleTouch()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                targetPos = hit.point;
                hasTarget = true;
            }
        }

#else
          if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
        {
            // ? Prevent moving if tapping on a UI button
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                targetPos = hit.point;
                hasTarget = true;
            }
        }
#endif
    }

    void MoveToTarget()
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0;

        if (dir.magnitude < stopDistance)
        {
            hasTarget = false;
            return;
        }

        dir.Normalize();
        cc.SimpleMove(dir * moveSpeed);
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, areaMin.x, areaMax.x);
        p.z = Mathf.Clamp(p.z, areaMin.y, areaMax.y);
        p.y = -0.62f;
        transform.position = p;
        // Smooth rotation
        if (dir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }
   
    public bool CanPickBeanBag()
    {
        if (stacked.Count >= maxStack) return false;

        return true;
    }
    // Call to attempt to pick up a bean bag (from ResourceArea)
    public bool TryPickupBean(GameObject beanPrefab)
    {
        if (!CanPickBeanBag())
        {
            return false;
        }
        GameObject bag = Instantiate(beanPrefab, stackAnchor);
        bag.transform.localPosition = Vector3.up * (0.25f + 0.35f * stacked.Count) + Vector3.back * 0.05f;
        bag.transform.localRotation = Quaternion.identity;
        stacked.Add(bag);
        return true;
    }

    // Called by CoffeeMachine or other interactors to remove one bag (returns GameObject)
    public GameObject PopOneBag()
    {
        if (stacked.Count == 0) return null;
        var bag = stacked[stacked.Count - 1];
        stacked.RemoveAt(stacked.Count - 1);
        // detach and return
        bag.transform.parent = null;
        // enable collider (if needed)
        foreach (var col in bag.GetComponentsInChildren<Collider>()) col.enabled = true;
        return bag;
    }

    // Helper: check if has at least one bag
    public bool HasBag() => stacked.Count > 0;
}
