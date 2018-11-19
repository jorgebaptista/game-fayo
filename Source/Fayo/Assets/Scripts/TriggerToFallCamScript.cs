using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#region Debug
#if UNITY_EDITOR
using UnityEditor;
#endif 
#endregion

public class TriggerToFallCamScript : MonoBehaviour
{
    [SerializeField]
    private Vector2 minLimit;
    [SerializeField]
    private Vector2 maxLimit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Camera.main.GetComponent<CameraScript>().SetupRealLimits(Camera.main.GetComponent<Camera>(), maxLimit, minLimit);
        }
    }

    #region Debug
#if UNITY_EDITOR

    [Header("Debug")]
    [Space]
    [SerializeField]
    [Tooltip("Settings for the debug rectangle that guide camera limits")]
    float dottedLinesDensity = 5f;

    private void OnDrawGizmosSelected()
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
#endif 
    #endregion
}
