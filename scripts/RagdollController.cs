using UnityEngine;

public class RagdollController : MonoBehaviour
{
    private Rigidbody[] ragdollRigidbodies;
    private Collider[] ragdollColliders;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();

        // Character ke andar (bones mein) jitni bhi Rigidbody hain, sabko dhoondo
        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();

        // Character ke andar jitne bhi Colliders hain (bones ke), sabko dhoondo
        ragdollColliders = GetComponentsInChildren<Collider>();

        // Shuru mein ragdoll OFF rakho (kinematic = true matlab physics inactive)
        SetRagdollState(false);
    }

    public void EnableRagdoll()
    {
        // Animator ko band karo — ab animation control nahi karegi
        if (animator != null)
            animator.enabled = false;

        // Ragdoll ko ON karo — ab physics/gravity body ko control karegi
        SetRagdollState(true);
    }

    void SetRagdollState(bool ragdollActive)
    {
        foreach (Rigidbody rb in ragdollRigidbodies)
        {
            // Ye "root" Rigidbody ko skip karta hai (jo shayad Enemy ki apni NavMeshAgent wali body pe ho)
            if (rb.gameObject == this.gameObject) continue;

            rb.isKinematic = !ragdollActive;
            // ragdollActive = true  -> isKinematic = false (physics on)
            // ragdollActive = false -> isKinematic = true  (physics off, animation control karti hai)
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col.gameObject == this.gameObject) continue;
            col.enabled = ragdollActive;
        }
    }
}