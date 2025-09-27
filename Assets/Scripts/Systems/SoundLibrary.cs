using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SoundLibrary : MonoBehaviour {
    #region 公共字段

	[Header("传统音效组（非武器）")]
	public SoundGroup[] generalSoundGroups;
	
	[Header("武器音效系统")]
	public WeaponSound[] weaponSounds;

    #endregion

    #region 私有字段

	private Dictionary<string, AudioClip[]> generalSoundDictionary = new Dictionary<string, AudioClip[]>();
	private Dictionary<string, WeaponSound> weaponSoundDictionary = new Dictionary<string, WeaponSound>();

    #endregion

    #region Unity生命周期

	private void Awake() {
		InitializeGeneralSounds();
		InitializeWeaponSounds();
	}

    #endregion

    #region 初始化方法

	private void InitializeGeneralSounds() {
		foreach (SoundGroup soundGroup in generalSoundGroups) {
			generalSoundDictionary.Add(soundGroup.groupID, soundGroup.group);
		}
	}

	private void InitializeWeaponSounds() {
		if (weaponSounds != null) {
			foreach (WeaponSound weaponSound in weaponSounds) {
				weaponSoundDictionary.Add(weaponSound.weaponName.ToLower(), weaponSound);
			}
		}
	}

    #endregion

    #region 音效获取方法

	public AudioClip GetClipFromName(string name) {
		// 尝试武器音效的智能匹配
		AudioClip weaponClip = GetWeaponSound(name);
		if (weaponClip != null) {
			return weaponClip;
		}

		// 尝试传统音效组
		if (generalSoundDictionary.ContainsKey(name)) {
			AudioClip[] sounds = generalSoundDictionary[name];
			return sounds[Random.Range(0, sounds.Length)];
		}
		
		// Debug.LogWarning($"声音 '{name}' 在声音库中未找到"); // （调试时解除注释）
		return null;
	}

	/// <summary>
	/// 武器音效获取系统
	/// </summary>
	private AudioClip GetWeaponSound(string soundRequest) {
		WeaponSoundRequest request = ParseWeaponSoundRequest(soundRequest);
		if (request == null) return null;

		// 直接尝试获取特定武器的音效
		if (!string.IsNullOrEmpty(request.weaponName)) {
			AudioClip clip = GetSpecificWeaponSound(request.weaponName, request.action);
			if (clip != null) return clip;
		}

		// 回退到通用武器音效
		return GetSpecificWeaponSound("generic", request.action);
	}

	private AudioClip GetSpecificWeaponSound(string weaponName, WeaponSoundAction action) {
		string key = weaponName.ToLower();
		if (!weaponSoundDictionary.ContainsKey(key)) return null;

		WeaponSound weaponSound = weaponSoundDictionary[key];
		AudioClip[] clips = null;

		switch (action) {
			case WeaponSoundAction.Shot:
				clips = weaponSound.shotSound;
				break;
			case WeaponSoundAction.Reload:
				clips = weaponSound.reloadSound;
				break;
		}

		if (clips != null && clips.Length > 0) {
			return clips[Random.Range(0, clips.Length)];
		}

		return null;
	}

    #endregion

    #region 音效解析和工具方法

	private WeaponSoundRequest ParseWeaponSoundRequest(string soundRequest) {
		if (string.IsNullOrEmpty(soundRequest)) return null;

		string request = soundRequest.ToLower();
		
		if (request.Contains("_")) {
			string[] parts = request.Split('_');
			if (parts.Length >= 2) {
				string weaponName = parts[0];
				string actionStr = parts[1];
				
				WeaponSoundAction action = WeaponSoundAction.Shot;
				if (actionStr.Contains("reload")) {
					action = WeaponSoundAction.Reload;
				}

				return new WeaponSoundRequest {
					weaponName = weaponName,
					action = action
				};
			}
		}

		return null;
	}


    #endregion

    #region 数据结构

	[System.Serializable]
	public class SoundGroup {
		public string groupID;
		public AudioClip[] group;
	}

	[System.Serializable]
	public class WeaponSound {
		public string weaponName;		
		public AudioClip[] shotSound;		
		public AudioClip[] reloadSound;
	}

	private class WeaponSoundRequest {
		public string weaponName;
		public WeaponSoundAction action;
	}

	private enum WeaponSoundAction {
		Shot,
		Reload
	}

    #endregion
}
