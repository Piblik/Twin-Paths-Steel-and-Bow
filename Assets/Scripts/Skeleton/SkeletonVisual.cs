using System;
using UnityEngine;

[RequireComponent (typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]

public class SkeletonVisual : MonoBehaviour
{
    private static readonly int Running = Animator.StringToHash(IsRunning);
    private static readonly int SpeedMultiplier = Animator.StringToHash(ChasingSpeedMultiplier);
    private static readonly int Attack1 = Animator.StringToHash(Attack);
    private static readonly int Hit = Animator.StringToHash(TakeHit);
    private static readonly int Die = Animator.StringToHash(IsDie);
    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private EnemyEntity enemyEntity;
    [SerializeField] private GameObject enemyShadow;

    private Animator _animator;

    private const string IsRunning = "IsRunning";
    private const string ChasingSpeedMultiplier = "ChasingSpeedMultiplier";
    private const string Attack = "Attack";
    private const string TakeHit = "TakeHit";
    private const string IsDie = "IsDie";

    SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        enemyAI.OnEnemyAttack += enemyAI_OnEnemyAttack;
        enemyEntity.OnTakeHit += enemyEntity_OnTakeHit;
        enemyEntity.OnDeath += enemyEntity_OnDeath;
    }

    private void Update()
    {
        _animator.SetBool(Running, enemyAI.IsRunning());
        _animator.SetFloat(SpeedMultiplier, enemyAI.GetRoamingAnimationSpeed());
    }

    private void TriggerAtackAnimationTurnOff()
    {
        enemyEntity.PolygonColliderTurnOff();
    }

    private void TriggerAtackAnimationTurnOn()
    {
        enemyEntity.PolygonColliderTurnOn();
    }

    private void enemyAI_OnEnemyAttack(object sender, EventArgs e)
    {
        _animator.SetTrigger(Attack1);
    }

    public void enemyEntity_OnTakeHit(object sender, EventArgs e)
    {
        _animator.SetTrigger(Hit);
    }

    private void enemyEntity_OnDeath(object sender, EventArgs e)
    {
        _animator.SetBool(Die, true);
        _spriteRenderer.sortingOrder = -1;
        enemyShadow.SetActive(false);
    }

    private void OnDestroy()
    {
        enemyAI.OnEnemyAttack -= enemyAI_OnEnemyAttack;
        enemyEntity.OnTakeHit -= enemyEntity_OnTakeHit;
        enemyEntity.OnDeath -= enemyEntity_OnDeath;
    }
}
