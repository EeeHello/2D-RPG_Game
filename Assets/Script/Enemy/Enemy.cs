using System;
using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    public Entity_Combat combat { get; private set; }
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;
    public Enemy_AttackState attackState;
    public Enemy_BattleState battleState;
    public Enemy_DeadState deadState;
    public Enemy_StunnedState stunnedState;

    [Header("Battle details")]
    public float battleMoveSpeed = 3f;
    public float attackDistance = 2f;
    public float attackCD = 0.5f;
    public bool canChasePlayer = true;
    [Space]
    public float battleTimeDuration = 5f;
    public float minRetreatDistance = 1f;
    public Vector2 retreatVelocity;

    [Header("Stunned state details")]
    public float stunnedDuration;
    public Vector2 stunnedVelocity = new Vector2(7, 7);
    [SerializeField] protected bool canBeStunned;

    [Header("Movement details")]
    public float idleTime = 2;
    public float moveSpeed = 1.4f;
    [Range(0f, 2f)]
    public float moveAnimSpeedMultiplier = 1f;


    [Header("Player detection")]
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private Transform playerCheck;
    [SerializeField] private float playerCheckDistance = 10f;
    public Transform player { get; private set; }

    private float baseMoveSpeed;
    private float baseBattleSpeed;
    private float baseAnimSpeed;

    protected override void Awake()
    {
        base.Awake();

        combat = GetComponent<Entity_Combat>();

        baseMoveSpeed = moveSpeed;
        baseBattleSpeed = battleMoveSpeed;
        baseAnimSpeed = animator.speed;
    }

    public virtual void SpecialAttack()
    {

    }

    public void EnableCounterWindow(bool enable) => canBeStunned = enable;
    public override void EntityDeath()
    {
        base.EntityDeath();

        stateMachine.ChangeState(deadState);
    }

    private void HandlePlayerDeath()
    {
        stateMachine.ChangeState(idleState);
    }

    public void TryEnterBattleState(Transform player)
    {

        this.player = player;
        FaceTarget(player); 


        if (stateMachine.currentState == battleState || stateMachine.currentState == attackState)
        {
            return;
        }

        stateMachine.ChangeState(battleState);
    }

    public void FaceTarget(Transform target)
    {
        if (target == null) return;

        float dir = target.position.x - transform.position.x;
        HandleFlip(dir);

    } 

    public Transform GetPlayerReference()
    {
        if (player == null)
        {
            RaycastHit2D hit = PlayerDetected();
            if (hit.collider != null)
            {
                player = hit.transform;
            }
        }

        return player;
    }

    public RaycastHit2D PlayerDetected()
    {
        RaycastHit2D hit =
            Physics2D.Raycast(playerCheck.position, Vector2.right * facingDir, playerCheckDistance, whatIsPlayer | whatIsGround);

        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player"))
        {
            return default;
        }

        return hit;
    }

    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        Debug.Log($"moveSpeed on slow start: {moveSpeed}");

        float speedMultiplier = 1 - slowMultiplier;

        moveSpeed = moveSpeed * speedMultiplier;
        battleMoveSpeed = battleMoveSpeed * speedMultiplier;
        animator.speed = animator.speed * speedMultiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = baseMoveSpeed;
        battleMoveSpeed = baseBattleSpeed;
        animator.speed = baseAnimSpeed;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (facingDir * playerCheckDistance), playerCheck.position.y));

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (facingDir * attackDistance), playerCheck.position.y));

        Gizmos.color = Color.green;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (facingDir * minRetreatDistance), playerCheck.position.y));



    }

    private void OnEnable()
    {
        // Subscribe HandlePlayerDeath to the invoker OnPlayerDeath
        // Whenever OnPlayerDeath runs -> will notify enemies that player died (Runs handlePD too)
        Player.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath;
    }

}
