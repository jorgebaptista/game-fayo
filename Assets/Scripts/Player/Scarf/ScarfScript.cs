using UnityEngine;

/// <summary>Fits the original scarf animation between Fayo and the latched branch.</summary>
public class ScarfScript : MonoBehaviour
{
    // Vector from the artist's pivot to the tip of the fully extended sprite.
    private static readonly Vector2 Tip = new Vector2(4.316f, 3.457f);
    private PlayerScript player;
    private Animator animator;
    private bool retracting;
    private Transform key;

    internal void ReachForKey(Transform target)
    {
        key = target;
        gameObject.SetActive(true);
        // The level freezes as soon as the key is claimed.
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    private void Awake()
    {
        player = GetComponentInParent<PlayerScript>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        retracting = false;
        animator.SetTrigger("Success");
    }

    private void LateUpdate()
    {
        if (retracting || (!key && !player.BranchCollider)) return;
        // Only the player's joint drives physics. A second dynamic body on a
        // child transform fights it, especially when swinging across the pivot.
        Vector2 reach = player.transform.InverseTransformPoint(key ? key.position : player.BranchCollider.transform.position);
        transform.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Tip, reach));
        transform.localScale = Vector3.one * (reach.magnitude / Tip.magnitude);
    }

    /// <summary>Let the existing end clip draw the scarf back from its last pose.</summary>
    public void Retract()
    {
        retracting = true;
        animator.SetTrigger("Done");
    }
}
