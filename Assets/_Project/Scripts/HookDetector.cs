using System;
using UnityEngine;
using System.Collections;

public class HookDetector : MonoBehaviour
{
    static readonly int _emissionColor = Shader.PropertyToID("_EmissionColor");

    [Header("References")]
    [SerializeField] Material _flashingMaterial;
    [SerializeField] Material _originalMaterial;
    [SerializeField] string _cubeTag;

    [Header("Settings")]
    [SerializeField] int _flashCount = 3;
    [SerializeField] float _flashDuration = 0.1f;
    [SerializeField] float _flashIntensity = 5;

    Color _originalEmission;
    Color _flashColor;

    void Awake()
    {
        _originalEmission = _originalMaterial.GetColor(_emissionColor);
        _flashColor = Color.white * _flashIntensity;

        // Reset emission in case the game was previously closed mid-flash.
        ResetFlashingMaterial();
    }

    void ResetFlashingMaterial()
    {
        _flashingMaterial.SetColor(_emissionColor, _originalEmission);
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag(_cubeTag))
        {
            Flash();
        }
    }

    void Flash()
    {
        StartCoroutine(FlashCoroutine());
    }

    IEnumerator FlashCoroutine()
    {
        for (int i = 0; i < _flashCount; i++)
        {
            yield return LerpEmission(_originalEmission, _flashColor);
            yield return LerpEmission(_flashColor, _originalEmission);
        }
    }

    IEnumerator LerpEmission(Color start, Color end)
    {
        float elapsed = 0f;

        while (elapsed < _flashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _flashDuration);

            _flashingMaterial.SetColor(_emissionColor, Color.Lerp(start, end, t));

            yield return null;
        }

        _flashingMaterial.SetColor(_emissionColor, end);
    }

    void OnApplicationQuit()
    {
        ResetFlashingMaterial();
    }
}