using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMacheteController : MonoBehaviour
{ 

    [Header("Player Refs")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerActionState playerActionState;

    [Header("Exertion")]
    [SerializeField] private PlayerExertionController exertion;
    [SerializeField] private float baseCost = 0.5f;

    [Header("Debugging")]
    [SerializeField] private Animator animator;
    [SerializeField] private FacingDirection faceDir;
    // also for debugging
    public FacingDirection FaceDir => faceDir;

    [Header("Machete Refs")]
    [SerializeField] private MacheteController machete;
    [SerializeField] private bool isMacheting;
    public bool IsMacheting => isMacheting;

    [Header("Object Refs")]
    [SerializeField] private DamageableObjectController currentObject;
    [SerializeField] private DamageableObjectController lockedObject;

    [Header("Debug")]
    [SerializeField] private bool debug = false;

    [SerializeField] private bool hitMultipleTargets = false;
    private readonly List<DamageableObjectController> hitTargets = new();

    private void Awake()
    {
        if (!playerController) playerController = GetComponent<PlayerController>();
        if (!animator) animator = GetComponent<Animator>();
        if (!playerActionState) playerActionState = GetComponent<PlayerActionState>();
        if (!exertion) exertion = GetComponent<PlayerExertionController>();
    }


    private void Update()
    {
        // for debugging (seeing the player facing direction)
        faceDir = playerController.Facing;

    }

    public void UseMachete()
    {
        BeginSwing();
    }

    public void SetHitTarget(DamageableObjectController obj)
    {
        if (!obj) return;

        if (!hitTargets.Contains(obj))
            hitTargets.Add(obj);

        currentObject = GetClosestHitTarget();
    }

    public void ClearHitTarget(DamageableObjectController obj)
    {
        if (!obj) return;

        hitTargets.Remove(obj);

        if (currentObject == obj)
            currentObject = GetClosestHitTarget();
    }

    private DamageableObjectController GetClosestHitTarget()
    {
        DamageableObjectController closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (DamageableObjectController obj in hitTargets)
        {
            if (!obj) continue;

            float distance = Vector2.Distance(transform.position, obj.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = obj;
            }
        }

        return closest;
    }

    public void BeginSwing()
    {
        if (playerActionState.IsBusy) return;
        if (isMacheting) return;

        currentObject = GetClosestHitTarget();

        // don't allow swing if nothing is there
        //if (currentObject == null) return;

        lockedObject = currentObject;

        // if (lockedObject == null) return;

        animator.SetBool("IsMacheting", true);
        machete.PlayMacheteSideSwing();
        isMacheting = true;
        playerActionState.SetActionState(PlayerState.Macheting);
    }

    // --- animation events --- //
    public void OnImpact()
    {
        if (hitMultipleTargets)
        {
            bool hitSomething = false;

            for (int i = hitTargets.Count - 1; i >= 0; i--)
            {
                if (hitTargets[i] == null)
                {
                    hitTargets.RemoveAt(i);
                    continue;
                }

                exertion.ApplyExertion(baseCost, hitTargets[i].ExertionMultiplier);
                hitTargets[i].RegisterHit();
                hitSomething = true;
            }

            if (!hitSomething)
            {
                exertion.ApplyExertion(baseCost, 1f);
            }

            return;
        }

        if(lockedObject != null)
        {
            exertion.ApplyExertion(baseCost, lockedObject.ExertionMultiplier);
            lockedObject.RegisterHit();
            
        } else
        {
            exertion.ApplyExertion(baseCost, 1f);
        }

    }

    public void EndSwing()
    {
        // in case player gets stuck in swing
        if (debug) Debug.Log("EndSwing triggered");

        lockedObject = null;
        animator.SetBool("IsMacheting", false);
        isMacheting = false;
        playerActionState.ClearActionState();
    }

}
