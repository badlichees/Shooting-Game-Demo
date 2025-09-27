using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour {

	public LayerMask collisionMask;
	public Color trailColour;
	private float speed = 10;
	private float damage = 1;

	private float lifetime = 3;
	private float skinWidth = .1f;

	private void Start() {
		Destroy(gameObject, lifetime);

		// 生成时检查是否已经在碰撞体内，防止在墙内等位置生成子弹
		Collider[] initialCollisions = Physics.OverlapSphere(transform.position, .1f, collisionMask);
		if (initialCollisions.Length > 0) {
			OnHitObject(initialCollisions[0], transform.position);
		}

		GetComponent<TrailRenderer>().material.SetColor("_TintColor", trailColour);
	}

	public void SetSpeed(float newSpeed) {
		speed = newSpeed;
	}
	
	private void Update () {
		float moveDistance = speed * Time.deltaTime;
		CheckCollisions(moveDistance);
		transform.Translate(Vector3.forward * moveDistance);
	}


	// 使用射线检测预测下一帧可能的碰撞，防止高速穿透
	private void CheckCollisions(float moveDistance) {
		Ray ray = new Ray(transform.position, transform.forward);
		RaycastHit hit;

		// skinWidth可防止因浮点误差导致的穿透问题
		if (Physics.Raycast(ray, out hit, moveDistance + skinWidth, collisionMask, QueryTriggerInteraction.Collide)) {
			OnHitObject(hit.collider, hit.point);
		}
	}

	// 处理子弹命中逻辑：对可伤害对象造成伤害，然后销毁子弹
	private void OnHitObject(Collider c, Vector3 hitPoint) {
		IDamageable damageableObject = c.GetComponent<IDamageable>();
		if (damageableObject != null) {
			damageableObject.TakeHit(damage, hitPoint, transform.forward);
		}
		GameObject.Destroy(gameObject);
	}
}
