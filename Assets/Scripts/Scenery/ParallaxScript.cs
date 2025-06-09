using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxScript : MonoBehaviour
{
    [System.Serializable]
    private struct ParallaxBG
    {
        [SerializeField]
        private string name;
        public Transform backgroundTransform;
        public float parallaxScale;
    }

    [SerializeField]
    private ParallaxBG[] backgrounds;

    [SerializeField]
    private float smoothing = 1f;

    private Transform cameraTransform;
    private Vector3 previousCamPosition;

    private void Awake()
    {
        cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        previousCamPosition = cameraTransform.position;
    }

    private void Update()
    {
        foreach (ParallaxBG background in backgrounds)
        {
            float parallax = (previousCamPosition.x - cameraTransform.position.x) * background.parallaxScale;

            float backgroundTargetX = background.backgroundTransform.position.x + parallax;

            Vector3 backgroundTargetPos = new Vector3(backgroundTargetX, background.backgroundTransform.position.y, background.backgroundTransform.position.z);

            background.backgroundTransform.position = Vector3.Lerp(background.backgroundTransform.position, backgroundTargetPos, smoothing * Time.deltaTime);
        }

        previousCamPosition = cameraTransform.position;
    }
}
