using UnityEngine;
using System.Collections;

public class Gun : MonoBehaviour {
    #region 公共枚举和字段

	public enum FireMode { Auto, Burst, Single };
	public FireMode fireMode;

	public Transform[] projectileSpawn;
	public Projectile projectile;
	public float msBetweenShots = 100;
	public float muzzleVelocity = 35;
	public int burstCount;
	public int projectilesPerMag;
	public float reloadTime = .3f;

	public Vector2 kickMinMax = new Vector2(.05f,.2f);
	public Vector2 recoilAngleMinMax = new Vector2(3,5);
	public float recoilMoveSettleTime = .1f;
	public float recoilRotationSettleTime = .1f;

	public Transform shell;
	public Transform shellEjection;
	public string gunName = "Gun 01";
	

    #endregion

    #region 私有字段

	private MuzzleFlash muzzleflash;
	private float nextShotTime;
	private bool triggerReleasedSinceLastShot;
	private int shotsRemainingInBurst;
	private int projectilesRemainingInMag;
	private bool isReloading;

	// 后坐力相关
	private Vector3 recoilSmoothDampVelocity;
	private float recoilRotSmoothDampVelocity;
	private float recoilAngle;

    #endregion

    #region 属性

	public int ProjectilesRemainingInMag => projectilesRemainingInMag;
	public bool IsReloading => isReloading;
	public string GunName => gunName;

    #endregion

    #region Unity生命周期

	private void Start() {
		muzzleflash = GetComponent<MuzzleFlash>();
		shotsRemainingInBurst = burstCount;
		projectilesRemainingInMag = projectilesPerMag;
		
		TriggerAmmoChangedEvent();
	}

	private void LateUpdate() {
		// 使用SmoothDamp实现武器后坐力的平滑回弹效果
		transform.localPosition = Vector3.SmoothDamp(transform.localPosition, Vector3.zero, ref recoilSmoothDampVelocity, recoilMoveSettleTime);
		recoilAngle = Mathf.SmoothDamp(recoilAngle, 0, ref recoilRotSmoothDampVelocity, recoilRotationSettleTime);
		transform.localEulerAngles = transform.localEulerAngles + Vector3.left * recoilAngle;

		// 弹药耗尽时自动触发换弹
		if (!isReloading && projectilesRemainingInMag == 0) {
			Reload();
		}
	}

    #endregion

    #region 射击系统

	private void Shoot() {
		if (!isReloading && Time.time > nextShotTime && projectilesRemainingInMag > 0) {
			
			// 根据不同射击模式限制开火频率
			if (fireMode == FireMode.Burst) {
				if (shotsRemainingInBurst == 0) {
					return;
				}
				shotsRemainingInBurst--;
			}
			else if (fireMode == FireMode.Single) {
				if (!triggerReleasedSinceLastShot) {
					return;
				}
			}

			// 遍历所有发射点，生成子弹实例
			int shotsFired = 0;
			for (int i = 0; i < projectileSpawn.Length; i++) {
				if (projectilesRemainingInMag == 0) {
					break;
				}
				projectilesRemainingInMag--;
				shotsFired++;
				nextShotTime = Time.time + msBetweenShots / 1000;
				
				Projectile newProjectile = Instantiate(projectile, projectileSpawn[i].position, projectileSpawn[i].rotation) as Projectile;
				newProjectile.SetSpeed(muzzleVelocity);
			}

			// 生成弹壳、枪口闪光等射击特效
			if (shell != null && shellEjection != null) {
				Instantiate(shell, shellEjection.position, shellEjection.rotation);
			}
			
			if (muzzleflash != null) {
				muzzleflash.Activate();
			}
			
			// 应用随机后坐力：位置后退 + 角度上抬，模拟真实武器后坐力
			transform.localPosition -= Vector3.forward * Random.Range(kickMinMax.x, kickMinMax.y);
			recoilAngle += Random.Range(recoilAngleMinMax.x, recoilAngleMinMax.y);
			recoilAngle = Mathf.Clamp(recoilAngle, 0, 30);

			// 通过事件系统通知其他模块射击发生
			TriggerWeaponFiredEvent(shotsFired);
			TriggerAmmoChangedEvent();
			TriggerShootSoundEvent();
		}
	}

    #endregion

    #region 换弹系统

	public void Reload() {
		if (!isReloading && projectilesRemainingInMag != projectilesPerMag) {
			StartCoroutine(AnimateReload());
		}
	}

	private IEnumerator AnimateReload() {
		isReloading = true;
		
		// 通知UI更新换弹状态
		TriggerReloadStartEvent();
		
		yield return new WaitForSeconds(0.2f);
		
		// 播放换弹音效
		TriggerReloadSoundEvent();

		float reloadSpeed = 1f / reloadTime;
		float percent = 0;
		Vector3 initialRot = transform.localEulerAngles;
		float maxReloadAngle = 30;

		while (percent < 1) {
			percent += Time.deltaTime * reloadSpeed;
			// 使用抛物线函数创建非线性动画曲线，实现先快后慢的换弹动作
			float interpolation = (-Mathf.Pow(percent, 2) + percent) * 4;
			float reloadAngle = Mathf.Lerp(0, maxReloadAngle, interpolation);
			transform.localEulerAngles = initialRot + Vector3.left * reloadAngle;

			yield return null;
		}

		isReloading = false;
		projectilesRemainingInMag = projectilesPerMag;
		
		// 换弹完成，恢复弹药并通知相关系统
		TriggerReloadCompleteEvent();
		TriggerAmmoChangedEvent();
	}

    #endregion

    #region 公共控制方法

	public void Aim(Vector3 aimPoint) {
		if (!isReloading) {
			transform.LookAt(aimPoint);
		}
	}

	public void OnTriggerHold() {
		Shoot();
		triggerReleasedSinceLastShot = false;
	}

	public void OnTriggerRelease() {
		triggerReleasedSinceLastShot = true;
		shotsRemainingInBurst = burstCount;
	}

    #endregion

    #region 事件触发方法

	private void TriggerWeaponFiredEvent(int shotsFired) {
		EventData fireData = EventData.CreateWeaponFiredData(transform.position, gameObject, projectilesRemainingInMag);
		EventManager.TriggerEvent(GameEventType.WeaponFired, fireData);
	}

	private void TriggerAmmoChangedEvent() {
		EventData ammoData = EventData.CreateAmmoChangedData(gameObject, projectilesRemainingInMag, projectilesPerMag);
		EventManager.TriggerEvent(GameEventType.AmmoChanged, ammoData);
	}

	private void TriggerReloadStartEvent() {
		EventData reloadData = EventData.CreateWeaponReloadStartData(gameObject, reloadTime);
		EventManager.TriggerEvent(GameEventType.WeaponReloadStart, reloadData);
	}

	private void TriggerReloadCompleteEvent() {
		EventData reloadCompleteData = EventData.CreateWeaponReloadCompleteData(gameObject, projectilesRemainingInMag);
		EventManager.TriggerEvent(GameEventType.WeaponReloadComplete, reloadCompleteData);
	}

	private void TriggerShootSoundEvent() {
		string soundName = $"{gunName}_Shot";
		EventData soundData = EventData.CreateSound3DData(soundName, transform.position);
		EventManager.TriggerEvent(GameEventType.PlaySound3D, soundData);
	}

	private void TriggerReloadSoundEvent() {
		string soundName = $"{gunName}_Reload";
		EventData soundData = EventData.CreateSound3DData(soundName, transform.position);
		EventManager.TriggerEvent(GameEventType.PlaySound3D, soundData);
	}

    #endregion
}
