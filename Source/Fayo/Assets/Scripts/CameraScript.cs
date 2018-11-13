using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#region Debug
#if UNITY_EDITOR
using UnityEditor;
#endif 
#endregion


public class CameraScript : MonoBehaviour
{
    [Header("Camera Scroll Properties")]
    [Space]
    [SerializeField]
    private float delay = 0.2f;

    [Space]
    [SerializeField]
    [Tooltip("Should Camera follow player? Most probably yes (by deffault)")]
    private bool followPlayer = true;
    [SerializeField]
    [Tooltip("Target for camera to follow if 'followPlayer' is unchecked.")]
    private Transform target;
    private Transform playerTransform;

    [Header("Limits")]
    [Space]
    [SerializeField]
    [Tooltip("Limit camera movement? (ej. not allowing camera to go outside boundaries of map) " +
        "Must set limits according to map size, use the magenta rectangle in the editor as a guiding.")]
    private bool useLimits;

    [SerializeField]
    private Vector2 minLimit;
    [SerializeField]
    private Vector2 maxLimit;

    private float minLimitX, maxLimitX, minLimitY, maxLimitY;
    private float horizontalExtent, verticalExtent;

    private Vector3 targetPosition, velocity, offset, lastOffsetPosition;

    private void SetupRealLimits(Camera camera)
    {
        if (camera.orthographic)
        {
            verticalExtent = camera.orthographicSize;
            horizontalExtent = verticalExtent * ((float)Screen.width / Screen.height);

            minLimitX = minLimit.x + horizontalExtent;
            maxLimitX = maxLimit.x - horizontalExtent;

            minLimitY = minLimit.y + verticalExtent;
            maxLimitY = maxLimit.y - verticalExtent;
            return;
        }

        minLimitX = minLimit.x;
        maxLimitX = maxLimit.x;

        minLimitY = minLimit.y;
        maxLimitY = maxLimit.y;

        Debug.LogWarning("You might want to change camera to Orthographic.");
    }

    public bool IsOutsideCamera(float positionX = 0, float positionY = 0)
    {


        if (positionX > 0) return Mathf.Abs(positionX - targetPosition.x) > horizontalExtent;
        else return (positionY - targetPosition.y) < -verticalExtent;
    }

    public bool IsOutsideCameraX(float positionX)
    {
        return positionX > maxLimit.x || positionX < minLimit.x;
    }

    public bool IsOutsideCameraY(float positionY)
    {
        return positionY < minLimit.y;
    }

    private void Awake()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

        SetupRealLimits(GetComponent<Camera>());
        offset = transform.position;


    }
    
    private void LateUpdate()
    {
        if (!followPlayer)
        {
            if (target != null) targetPosition = target.position;
            else
            {
                Debug.LogWarning("Should assign a target for camera to follow if <b>followPlayer</b> is unchecked.");
                followPlayer = true;
            }
        }
        else targetPosition = playerTransform.position;

        targetPosition.y += offset.y;
        targetPosition.z += offset.z;

        if (useLimits)
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x,
                minLimitX, maxLimitX);
            targetPosition.y = Mathf.Clamp(targetPosition.y,
                minLimitY, maxLimitY);
        }

        transform.position = Vector3.SmoothDamp(transform.position,
            targetPosition, ref velocity, delay);
    }

    #region Debug
#if UNITY_EDITOR

    [Header("Debug")]
    [Space]
    [SerializeField]
    [Tooltip("Settings for the debug rectangle that guide camera limits")]
    float dottedLinesDensity = 5f;

    private void OnDrawGizmos()
    {
        if (useLimits)
        {
            Vector3[] debugLimits = {
                new Vector2(minLimit.x, minLimit.y),
                new Vector2(minLimit.x, maxLimit.y),

                new Vector2(maxLimit.x, maxLimit.y),
                new Vector2(maxLimit.x, minLimit.y),

                new Vector2(minLimit.x, minLimit.y),
                new Vector2(maxLimit.x, minLimit.y),

                new Vector2(maxLimit.x, maxLimit.y),
                new Vector2(minLimit.x, maxLimit.y)
            };

            Handles.color = Color.magenta;
            Handles.DrawDottedLines(debugLimits, dottedLinesDensity);
        }
    }
#endif 
    #endregion
}
