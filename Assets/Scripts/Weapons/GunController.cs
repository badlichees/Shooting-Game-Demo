using UnityEngine;
using System.Collections;

public class GunController : MonoBehaviour {
	public Transform weaponHold;
	public Gun[] allGuns;

	private Gun equippedGun;
	private int currentWeaponIndex = -1;

	public Gun EquippedGun => equippedGun;
	public int CurrentWeaponIndex => currentWeaponIndex;
	public bool HasWeaponEquipped => equippedGun != null;

    #region 初始化和武器管理

	private void Start() {
		// 初始化时如果有武器，装备第一把
		if (allGuns != null && allGuns.Length > 0) {
			EquipGun(0);
		}
	}


	public void EquipGun(Gun gunToEquip) {
		if (gunToEquip == null) {
			// Debug.LogWarning("尝试装备空武器！"); // （调试时解除注释）
			return;
		}

		// 销毁当前武器
		if (equippedGun != null) {
			Destroy(equippedGun.gameObject);
		}

		// 装备新武器
		equippedGun = Instantiate(gunToEquip, weaponHold.position, weaponHold.rotation) as Gun;
		equippedGun.transform.parent = weaponHold;

		// 更新当前武器索引
		for (int i = 0; i < allGuns.Length; i++) {
			if (allGuns[i] == gunToEquip) {
				currentWeaponIndex = i;
				break;
			}
		}

		// 触发武器装备事件
		TriggerWeaponEquippedEvent();
	}

	public void EquipGun(int weaponIndex) {
		if (weaponIndex < 0 || weaponIndex >= allGuns.Length) {
			// Debug.LogWarning($"无效的武器索引: {weaponIndex}"); // （调试时解除注释）
			return;
		}

		currentWeaponIndex = weaponIndex;
		EquipGun(allGuns[weaponIndex]);
	}


    #endregion

    #region 武器控制和属性

	public void OnTriggerHold() {
		if (equippedGun != null) {
			equippedGun.OnTriggerHold();
		}
	}

	public void OnTriggerRelease() {
		if (equippedGun != null) {
			equippedGun.OnTriggerRelease();
		}
	}

	public void Aim(Vector3 aimPoint) {
		if (equippedGun != null) {
			equippedGun.Aim(aimPoint);
		}
	}

	public void Reload() {
		if (equippedGun != null) {
			equippedGun.Reload();
		}
	}


	public float GunHeight {
		get {
			return weaponHold.position.y;
		}
	}

	// 获取当前武器的弹药信息
	public int GetCurrentAmmo() {
		return equippedGun != null ? equippedGun.ProjectilesRemainingInMag : 0;
	}

	// 获取当前武器是否在换弹
	public bool IsReloading() {
		return equippedGun != null && equippedGun.IsReloading;
	}

	// 获取当前武器名称
	public string GetCurrentWeaponName() {
		return equippedGun != null ? equippedGun.GunName : "None";
	}


	private void TriggerWeaponEquippedEvent() {
		if (equippedGun != null) {
			EventData weaponData = EventData.CreateWeaponEquippedData(equippedGun.gameObject, equippedGun.GunName);
			EventManager.TriggerEvent(GameEventType.WeaponEquipped, weaponData);
			
			// Debug.Log($"已装备武器: {equippedGun.GunName} (索引: {currentWeaponIndex})"); // （调试时解除注释）
		}
	}

    #endregion
}