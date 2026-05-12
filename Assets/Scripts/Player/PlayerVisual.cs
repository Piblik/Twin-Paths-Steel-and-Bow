using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private static readonly int Running = Animator.StringToHash(IsRunning);
    private static readonly int Die = Animator.StringToHash(IsDie);
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private FlashBlink _flashBlink;

    private const string IsRunning = "IsRunning";
    private const string IsDie = "IsDie";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _flashBlink = GetComponent<FlashBlink>();
    }

    private void Start()
    {
        Player.Instance.OnPlayerDeath += _Player_OnPlayerDeath;
    }

    private void Update()
    {
        _animator.SetBool(Running, Player.Instance.IsRunning());

        if (Player.Instance.IsAlive())
        {
            AdjustplayerFacingDirection();
        }
    }

    private void _Player_OnPlayerDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(Die, true);
        _flashBlink.StopBlinking();
    }

    private void AdjustplayerFacingDirection()
    {
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerPosition = Player.Instance.GetPlayerScreenPosition();

        if (mousePos.x < playerPosition.x)
        {
            _spriteRenderer.flipX = true;
        }
        else
        {
            _spriteRenderer.flipX = false;
        }
    }

    private void OnDestroy()
    {
        Player.Instance.OnPlayerDeath += _Player_OnPlayerDeath;
    }
}
