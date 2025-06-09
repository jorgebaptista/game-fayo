using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScarfScript : MonoBehaviour
{
    [Header("Properties")]
    [Space]
    [SerializeField]
    private DistanceJoint2D playerJoint;
    [SerializeField]
    private DistanceJoint2D branchJoint;

    private bool isTouchingBranch, detaching;

    private Vector2 originalPosition;
    private Quaternion originalRotation;

    private Vector2 branchPosition;

    private Animator myAnimator;
    private Rigidbody2D myRigidBody2D;

    private PlayerScript playerScript;

    private void Awake()
    {
        myAnimator = GetComponent<Animator>();
        myRigidBody2D = GetComponent<Rigidbody2D>();

        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
    }

    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    private void LateUpdate()
    {
        if (detaching)
        {
            if (transform.position.x < branchPosition.x) transform.forward = Camera.main.transform.forward;
            else transform.forward = new Vector3(0, 0, -1);
        }
    }

    private void OnEnable()
    {
        isTouchingBranch = playerScript.IsTargettingBranch;

        if (isTouchingBranch)
        {
            myAnimator.SetTrigger("Success");

        }
        else myAnimator.SetTrigger("Fail");
    }

    private void OnDisable()
    {
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;

        playerJoint.enabled = false;

        branchJoint.connectedBody = null;
        branchJoint.enabled = false;

        detaching = false;
    }

    public void AttachToBranch(bool toggle = true)
    {
        if (toggle)
        {
            myRigidBody2D.isKinematic = false;

            branchJoint.connectedBody = playerScript.BranchCollider.attachedRigidbody;
            branchPosition = playerScript.BranchCollider.transform.position;

            playerScript.AttachToBranch();

            playerJoint.enabled = true;
            branchJoint.enabled = true; 
        }
        else
        {
            detaching = true;

            myRigidBody2D.isKinematic = true;

            branchJoint.connectedBody = null;

            playerJoint.enabled = false;
            branchJoint.enabled = false;

            myAnimator.SetTrigger("Done");
        }
    }
}
