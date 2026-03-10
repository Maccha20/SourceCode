using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Light_setting : MonoBehaviour
{

    [Range(0f, 8f)]
    public float intensity = 1f;             // ñæÇÈÇ≥
    [Range(0f, 1f)]
    public float shadowStrength = 0.6f;     // âeÇÃîZÇ≥

    // Start is called before the first frame update
    void Start()
    {
        Light directionalLight = FindObjectOfType<Light>();

        if (directionalLight != null && directionalLight.type == LightType.Directional)
        {

            directionalLight.intensity = intensity;
            directionalLight.shadowStrength = shadowStrength;

        }
        else
        {
            Debug.LogWarning("Directional Light Ç™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÇ≈ÇµÇΩÅB");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
