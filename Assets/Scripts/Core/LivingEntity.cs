using UnityEngine;

public class LivingEntity : MonoBehaviour, IDamageable {
    public float startingHealth;
	public float Health { get; protected set; }
	protected bool dead;

	protected virtual void Start() {
		Health = startingHealth;
	}

	public virtual void TakeHit(float damage, Vector3 hitPoint, Vector3 hitDirection) {
		// 可在此添加击中特效、音效、击退效果等（预留）

		TakeDamage (damage);
	}

	public virtual void TakeDamage(float damage) {
		Health -= damage;
		
		if (Health <= 0 && !dead) {
			Die();
		}
	}

	[ContextMenu("自毁（调试用）")]
	public virtual void Die() {
		dead = true;

		// 通过事件管理器触发死亡事件
		EventData deathData = EventData.CreateEntityDeathData(transform.position, gameObject);

		// 判断是敌人还是玩家杀死了这个实体，然后触发相应的事件
		if (this is Player) {
			EventManager.TriggerEvent(GameEventType.PlayerDeath, deathData);
		} else if (this is Enemy) {
			EventManager.TriggerEvent(GameEventType.EnemyDeath, deathData);
		}

		// 而且无论如何都会触发通用的实体死亡事件
		EventManager.TriggerEvent(GameEventType.EntityDeath, deathData);

		Destroy(gameObject);
	}
}
