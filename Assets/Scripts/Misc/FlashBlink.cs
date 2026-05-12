using System;
using UnityEngine;
using UnityEngine.Serialization;

public class FlashBlink : MonoBehaviour
{
    [SerializeField] private MonoBehaviour damagableObject;
    [SerializeField] private Material blinkMaterial;
    [SerializeField] private float blinkDuration = 0.2f;

    private float _blinkTimer;
    private Material _defaultMaterial;
    private SpriteRenderer _spriteRenderer;
    private bool _isBlinking;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _defaultMaterial = _spriteRenderer.material;

        _isBlinking = true;
    }

    private void Start()
    {
        if (damagableObject is Player player)
        {
            player.OnFlashBlink += DamagebleObject_OnFlashBlink;
        }
    }

    private void Update()
    {
        _blinkTimer -= Time.deltaTime;
        if (_blinkTimer < 0)
        {
            SetDefaultMaterial();
        }
    }

    public void StopBlinking()
    {
        SetDefaultMaterial();
        _isBlinking = false;
    }

    private void DamagebleObject_OnFlashBlink(object sender, EventArgs e)
    {
        SetBlinkingMaterial();
    }

    private void SetBlinkingMaterial() {
        _blinkTimer = blinkDuration;
        _spriteRenderer.material = blinkMaterial;
    }

    private void SetDefaultMaterial()
    {
        _spriteRenderer.material = _defaultMaterial;
    }

    private void OnDestroy()
    {
        if(damagableObject is Player player)
        {
            player.OnFlashBlink -= DamagebleObject_OnFlashBlink;
        }
    }
}
