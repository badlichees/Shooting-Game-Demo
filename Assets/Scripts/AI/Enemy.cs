using UnityEngine;
using System.Collections;

[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
public class Enemy : LivingEntity {

	public enum State {Idle, Chasing, Attacking};	
	public ParticleSystem deathEffect;

    #region 私有字段

    private State currentState;
    private UnityEngine.AI.NavMeshAgent pathfinder;
	private Transform target;
	private LivingEntity targetEntity;
	private Material skinMaterial;
	private Color originalColor;
	private float attackDistanceThreshold = .5f;
	private float timeBetweenAttacks = 1;
	private float damage = 1;
	private float nextAttackTime;
	private float myCollisionRadius;
	private float targetCollisionRadius;
	private bool hasTarget;

    #endregion

    #region Unity生命周期

    private void Awake() {
		pathfinder = GetComponent<UnityEngine.AI.NavMeshAgent>();
		
		if (GameObject.FindGameObjectWithTag ("Player") != null) {
			hasTarget = true;
			
			target = GameObject.FindGameObjectWithTag ("Player").transform;
			targetEntity = target.GetComponent<LivingEntity>();
			
			myCollisionRadius = GetComponent<CapsuleCollider>().radius;
			targetCollisionRadius = target.GetComponent<CapsuleCollider>().radius;
		}
	}
	
	protected override void Start() {
		base.Start ();

		if (hasTarget) {
            currentState = State.Chasing;
			// 监听玩家死亡事件，当玩家死亡时停止追击
			EventManager.AddListener(GameEventType.PlayerDeath, OnTargetDeath);
            StartCoroutine(UpdatePath());
        }

		// 触发敌人生成事件
		EventData spawnData = EventData.CreateEnemySpawnData(transform.position, gameObject);
		EventManager.TriggerEvent(GameEventType.EnemySpawn, spawnData);
	}

    private void Update() {
		if (hasTarget) {
            if (Time.time > nextAttackTime) {
                float sqrDstToTarget = (target.position - transform.position).sqrMagnitude;
                if (sqrDstToTarget < Mathf.Pow(attackDistanceThreshold + myCollisionRadius + targetCollisionRadius, 2)) {
                    nextAttackTime = Time.time + timeBetweenAttacks;
                    EventData soundData = EventData.CreateSound3DData("Enemy Attack", transform.position);
                    EventManager.TriggerEvent(GameEventType.PlaySound3D, soundData);
					StartCoroutine(Attack());
                }

            }
        }

    }

    #endregion

    #region 公共方法

    // 敌人的属性设置
    public void SetCharacteristics(float moveSpeed, int hitsToKillPlayer, float enemyHealth, Color skinColor) {
		pathfinder.speed = moveSpeed;

		if (hasTarget) {
			damage = Mathf.Ceil(targetEntity.startingHealth / hitsToKillPlayer);
		}
		startingHealth = enemyHealth;

        var main = deathEffect.main;
        main.startColor = new Color(skinColor.r, skinColor.g, skinColor.b, 1);

        skinMaterial = GetComponent<Renderer> ().material;
		skinMaterial.color = skinColor;
		originalColor = skinMaterial.color;
	}

	public override void TakeHit(float damage, Vector3 hitPoint, Vector3 hitDirection) {
		EventData soundData = EventData.CreateSound3DData("Impact", transform.position);
		EventManager.TriggerEvent(GameEventType.PlaySound3D, soundData);
		
		// 如果即将死亡，触发敌人死亡音效；并生成死亡特效，并在特效播放完成后销毁
		if (damage >= Health && !dead) {
			EventData deathSoundData = EventData.CreateSound3DData("Enemy Death", hitPoint);
			EventManager.TriggerEvent(GameEventType.PlaySound3D, deathSoundData);

            Destroy(Instantiate(deathEffect.gameObject, hitPoint, Quaternion.FromToRotation(Vector3.forward, hitDirection)), deathEffect.startLifetime);
			// Debug.Log("死亡特效播放"); // （调试时解除注释）
		}
		
		base.TakeHit(damage, hitPoint, hitDirection);
	}

	#endregion

	#region 私有方法

	private void OnTargetDeath(EventData data) {
		hasTarget = false;
		currentState = State.Idle;
		EventManager.RemoveListener(GameEventType.PlayerDeath, OnTargetDeath);
	}

	private void OnDestroy() {
		if (hasTarget) {
			EventManager.RemoveListener(GameEventType.PlayerDeath, OnTargetDeath);
		}
	}

	private IEnumerator Attack() {

		currentState = State.Attacking;
		pathfinder.enabled = false;

		Vector3 originalPosition = transform.position;
		Vector3 dirToTarget = (target.position - transform.position).normalized;
		// 计算攻击终点：玩家位置减去碰撞半径，避免敌人钻进玩家体内
		Vector3 attackPosition = target.position - dirToTarget * (myCollisionRadius);

		float attackSpeed = 3;
		float percent = 0;

		skinMaterial.color = Color.red;
		bool hasAppliedDamage = false;

		while (percent <= 1) {

			if (percent >= .5f && !hasAppliedDamage) {
				hasAppliedDamage = true;
				targetEntity.TakeDamage(damage);
			}

			percent += Time.deltaTime * attackSpeed;
			float interpolation = (-Mathf.Pow(percent,2) + percent) * 4;
			transform.position = Vector3.Lerp(originalPosition, attackPosition, interpolation);

			yield return null;
		}

		skinMaterial.color = originalColor;
		currentState = State.Chasing;
		pathfinder.enabled = true;
	}

	private IEnumerator UpdatePath() {
		float refreshRate = .25f;

		while (hasTarget) {
			if (currentState == State.Chasing) {
				Vector3 dirToTarget = (target.position - transform.position).normalized;
				Vector3 targetPosition = target.position - dirToTarget * (myCollisionRadius + targetCollisionRadius + attackDistanceThreshold/2);
				if (!dead) {
					pathfinder.SetDestination (targetPosition);
				}
			}
			yield return new WaitForSeconds(refreshRate);
		}
	}

    #endregion
}