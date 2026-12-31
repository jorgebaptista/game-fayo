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
    [Tooltip("Target for camera to follow if 'Follow Player' is unchecked.")]
    private Transform target;
    private Transform playerTransform;
    private PlayerScript player;

    [Header("Limits")]
    [Space]
    [SerializeField]
    [Tooltip("Limit camera movement? (ej. not allowing camera to go outside boundaries of map) " +
        "Must set limits according to map size, use the colored rectangle in the editor as a guiding.")]
    private bool useLimits;

    [SerializeField]
    private Vector2 minLimit;
    [SerializeField]
    private Vector2 maxLimit;

    private Vector2 currentMaxLimit, currentMinLimit;

    private float minLimitX, maxLimitX, minLimitY, maxLimitY;
    private float horizontalExtent, verticalExtent;

    private Vector3 targetPosition, velocity, offset, lastOffsetPosition;
    private float shakeStart, shakeDuration, shakeRange;

    #region Main
    private void Awake()
    {
        currentMaxLimit = maxLimit;
        currentMinLimit = minLimit;

        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        player = playerTransform.GetComponent<PlayerScript>();

        SetupRealLimits(GetComponent<Camera>(), maxLimit, minLimit);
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
            // Hold the riverbank framing until Fayo approaches the top edge.
            // Leave headroom for the highest arc, then resume normal follow on release.
            if (followPlayer && player.IsOnScarf)
                targetPosition.y = Mathf.Min(targetPosition.y - verticalExtent + 2.2f, minLimitY + 0.85f);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minLimitY, maxLimitY);
        }

        // Keep the visual kick out of the follow spring, even when a new hit interrupts it.
        var follow = Vector3.SmoothDamp(transform.position - lastOffsetPosition,
            targetPosition, ref velocity, delay);
        // A long drop can outrun the follow spring. Leave room below Fayo's feet.
        if (followPlayer && useLimits && playerTransform.position.y > currentMinLimit.y)
        {
            float highest = Mathf.Max(minLimitY, playerTransform.position.y + verticalExtent - 1.35f);
            follow.y = Mathf.Min(follow.y, highest);
        }
        lastOffsetPosition = ShakeOffset(Time.time - shakeStart);
        transform.position = follow + lastOffsetPosition;
    }
    #endregion

    #region Limits
    public void SetupRealLimits(Camera camera, Vector2 max, Vector2 min)
    {
        currentMaxLimit = max;
        currentMinLimit = min;

        if (camera.orthographic)
        {
            verticalExtent = camera.orthographicSize;
            horizontalExtent = verticalExtent * ((float)Screen.width / Screen.height);

            minLimitX = min.x + horizontalExtent;
            maxLimitX = max.x - horizontalExtent;

            minLimitY = min.y + verticalExtent;
            maxLimitY = max.y - verticalExtent;
            return;
        }

        Debug.LogError("Camera must be Orthographic.");
    }

    public bool IsOutsideCameraX(float positionX)
    {
        return positionX > currentMaxLimit.x || positionX < currentMinLimit.x;
    }

    public bool IsOutsideCameraY(float positionY)
    {
        return positionY < currentMinLimit.y;
    } 
    #endregion

    #region Shake
    public void ShakeCamera(float duration = 0.5f, float range = 2)
    {
        shakeStart = Time.time;
        shakeDuration = duration;
        // Legacy fall triggers requested a shake larger than Fayo's height.
        shakeRange = Mathf.Min(.4f, range);
    }

    private Vector3 ShakeOffset(float elapsed)
    {
        if (elapsed >= shakeDuration) return Vector3.zero;
        float remaining = 1f - elapsed / shakeDuration;
        // Start with a vertical impact and settle over game time, including pause.
        return new Vector3(.35f * Mathf.Sin(76f * elapsed), -Mathf.Cos(56f * elapsed), 0f)
            * (shakeRange * remaining * remaining);
    } 
    #endregion

    #region Debug
#if UNITY_EDITOR

    [Header("Debug")]
    [Space]
    [SerializeField]
    [Tooltip("Settings for the debug rectangle that guide camera limits")]
    float dottedLinesDensity = 5f;

    private void OnDrawGizmosSelected()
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
