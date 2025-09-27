using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(GunController))]
public class Player : LivingEntity {
    public float moveSpeed = 5;
	public Crosshairs crosshairs;
	private Camera viewCamera;
	private PlayerController controller;
	private GunController gunController;

    #region Unity生命周期和输入处理

    protected override void Start() {
		base.Start();

		// 触发玩家生成事件
		EventData spawnData = EventData.CreatePlayerSpawnData(transform.position, gameObject);
		EventManager.TriggerEvent(GameEventType.PlayerSpawn, spawnData);

		// 触发初始健康值事件
		EventData healthData = EventData.CreateHealthChangedData(gameObject, Health, startingHealth);
		EventManager.TriggerEvent(GameEventType.HealthChanged, healthData);
	}

	private void Awake() {
		controller = GetComponent<PlayerController> ();
		gunController = GetComponent<GunController> ();
		viewCamera = Camera.main;
		EventManager.AddListener(GameEventType.WaveStarted, OnNewWave);
	}

    private void Update() {
        // 移动输入
        Vector3 moveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        Vector3 moveVelocity = moveInput.normalized * moveSpeed;
        controller.Move(moveVelocity);

        // 视角朝向输入
        Ray ray = viewCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.up * gunController.GunHeight);
        float rayDistance;

        if (groundPlane.Raycast(ray, out rayDistance)) {
            Vector3 point = ray.GetPoint(rayDistance);
            //Debug.DrawLine(ray.origin,point,Color.red);
            controller.LookAt(point);
            crosshairs.transform.position = point;
            crosshairs.DetectTargets(ray);
            if ((new Vector2(point.x, point.z) - new Vector2(transform.position.x, transform.position.z)).sqrMagnitude > 1) {
                gunController.Aim(point);
            }
        }

        // 武器输入
        if (Input.GetMouseButton(0)) {
            gunController.OnTriggerHold();
        }
        if (Input.GetMouseButtonUp(0)) {
            gunController.OnTriggerRelease();
        }
        if (Input.GetKeyDown(KeyCode.R)) {
            gunController.Reload();
        }

        if (transform.position.y < -10) {
            TakeDamage(Health);
        }
    }

    #endregion
    
    #region 游戏逻辑和事件处理

    private void OnNewWave(EventData eventData) {
		Health = startingHealth;
		
		// 触发健康值变化事件
		EventData healthData = EventData.CreateHealthChangedData(gameObject, Health, startingHealth);
		EventManager.TriggerEvent(GameEventType.HealthChanged, healthData);
		
		if (gunController != null) {
            gunController.EquipGun(eventData.intValue - 1);
        }
	}

	public override void TakeDamage(float damage) {
		base.TakeDamage(damage);
		
		// 触发生命值变化事件
		EventData healthData = EventData.CreateHealthChangedData(gameObject, Health, startingHealth);
		EventManager.TriggerEvent(GameEventType.HealthChanged, healthData);
	}

	public override void Die() {
		EventData soundData = EventData.CreateSound3DData("Player Death", transform.position);
        EventManager.TriggerEvent(GameEventType.PlaySound3D, soundData);
		base.Die ();
	}

	private void OnDestroy() {
		EventManager.RemoveListener(GameEventType.WaveStarted, OnNewWave);
	}

    #endregion
}
