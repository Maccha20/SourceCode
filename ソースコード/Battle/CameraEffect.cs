using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal; 
using UnityEngine.Rendering;

public class CameraEffect : MonoBehaviour
{
    public Volume volume;
    private LensDistortion lensDistortion;

    void Start()
    {
        volume.profile.TryGet(out lensDistortion);
        StartCoroutine(DistortionRoutine());

    }
  
IEnumerator DistortionRoutine()
    {
        lensDistortion.intensity.value = 0.8f;
        lensDistortion.scale.value = 1.2f;

        float duration = 0.45f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;


            float ratio = Mathf.Clamp01(elapsed / duration);


            float strength = 1.0f - ratio;

            lensDistortion.intensity.value = strength * -0.8f;
            lensDistortion.scale.value = 1f + (strength * 0.2f);

            yield return null;
        }

        // ÅŒã‚ÉƒŠƒZƒbƒg
        lensDistortion.intensity.value = 0f;
        lensDistortion.scale.value = 1f;


    }
}
