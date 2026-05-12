using UnityEngine;

public class SwordVisual : MonoBehaviour
{
    private static readonly int Attack1 = Animator.StringToHash(Attack);

    [SerializeField] private Sword sword;

    private Animator _animator;
    private const string Attack = "Attack";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        sword.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void Sword_OnSwordSwing(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(Attack1);
    }

    public void TriggerEndAttackAnimation()
    {
        sword.AttackColliderTurnOff();
    }

    private void OnDestroy()
    {
        sword.OnSwordSwing += Sword_OnSwordSwing;
    }
}
