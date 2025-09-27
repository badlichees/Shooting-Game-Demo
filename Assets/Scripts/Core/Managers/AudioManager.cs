using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour {
    #region 字段和属性

    public enum AudioChannel {Master, Sfx, Music};

	public float masterVolumePercent { get; private set; }
	public float sfxVolumePercent { get; private set; }
	public float musicVolumePercent { get; private set; }

    public static AudioManager instance;

    private AudioSource sfx2DSource;
    private AudioSource[] musicSources;
    private int activeMusicSourceIndex;	
    private Transform audioListener;
    private Transform playerT;
    private SoundLibrary library;

    #endregion

    #region Unity生命周期
    private void Awake() {
		if (instance != null) {
			Destroy (gameObject);
		} else {

			instance = this;
			DontDestroyOnLoad(gameObject);

			library = GetComponent<SoundLibrary>();

			musicSources = new AudioSource[2];
			for (int i = 0; i < 2; i++) {
				GameObject newMusicSource = new GameObject("Music source " + (i + 1));
				musicSources [i] = newMusicSource.AddComponent<AudioSource>();
				newMusicSource.transform.parent = transform;
			}
			GameObject newSfx2Dsource = new GameObject("2D sfx source");
			sfx2DSource = newSfx2Dsource.AddComponent<AudioSource>();
			newSfx2Dsource.transform.parent = transform;

			audioListener = FindObjectOfType<AudioListener>().transform;
			if (FindObjectOfType<Player>() != null) {
				playerT = FindObjectOfType<Player>().transform;
			}

			masterVolumePercent = PlayerPrefs.GetFloat("master vol", 1);
			sfxVolumePercent = PlayerPrefs.GetFloat("sfx vol", 1);
			musicVolumePercent = PlayerPrefs.GetFloat("music vol", 1);

			// 注册场景切换事件
			SceneManager.sceneLoaded += OnSceneLoaded;

			SetupEventListeners();
		}
	}

    private void Update() {
        if (playerT != null) {
            audioListener.position = playerT.position;
        }
    }

	private void OnDestroy() {
		// 清理事件监听器
        EventManager.RemoveListener(GameEventType.PlaySound2D, OnPlaySound2D);
        EventManager.RemoveListener(GameEventType.PlaySound3D, OnPlaySound3D);
        EventManager.RemoveListener(GameEventType.PlayMusic, OnPlayMusic);
        EventManager.RemoveListener(GameEventType.StopMusic, OnStopMusic);
        
        // 清理场景切换事件
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

	#endregion

	private void SetupEventListeners() {
		// 先清理可能存在的监听器，再重新注册
		EventManager.RemoveListener(GameEventType.PlaySound2D, OnPlaySound2D);
        EventManager.RemoveListener(GameEventType.PlaySound3D, OnPlaySound3D);
        EventManager.RemoveListener(GameEventType.PlayMusic, OnPlayMusic);
        EventManager.RemoveListener(GameEventType.StopMusic, OnStopMusic);

		// 重新注册事件监听器
		EventManager.AddListener(GameEventType.PlaySound2D, OnPlaySound2D);
        EventManager.AddListener(GameEventType.PlaySound3D, OnPlaySound3D);
        EventManager.AddListener(GameEventType.PlayMusic, OnPlayMusic);
        EventManager.AddListener(GameEventType.StopMusic, OnStopMusic);
    }

    #region 事件处理
    private void OnPlaySound2D(EventData eventData) {
        PlaySound2D(eventData.stringValue);
    }

    private void OnPlaySound3D(EventData eventData) {
        PlaySound(eventData.stringValue, eventData.position);
    }

    private void OnPlayMusic(EventData eventData) {
        PlayMusic(eventData.sourceObject.GetComponent<AudioClip>(), eventData.floatValue);
    }

    private void OnStopMusic(EventData eventData) {
        foreach (var source in musicSources) {
            source.Stop();
        }
    }

    #endregion

    #region 场景管理

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		// 场景切换后重新查找玩家对象
		if (playerT == null) {
			Player player = FindObjectOfType<Player>();
			if (player != null) {
				playerT = player.transform;
			}
		}

		// 重新查找音频监听器（可能在新场景中）
		AudioListener listener = FindObjectOfType<AudioListener>();
		if (listener != null) {
			audioListener = listener.transform;
		}

		// 确保事件监听器在新场景中正常工作
		if (EventManager.Instance != null) {
			SetupEventListeners();
		}

		// Debug.Log($"音频管理器: 场景 '{scene.name}' 已加载。找到玩家: {playerT != null}, 找到音频监听器: {audioListener != null}"); // （调试时解除注释）
	}

    #endregion

	public void SetVolume(float volumePercent, AudioChannel channel) {
		switch (channel) {
		case AudioChannel.Master:
			masterVolumePercent = volumePercent;
			break;
		case AudioChannel.Sfx:
			sfxVolumePercent = volumePercent;
			break;
		case AudioChannel.Music:
			musicVolumePercent = volumePercent;
			break;
		}

		musicSources [0].volume = musicVolumePercent * masterVolumePercent;
		musicSources [1].volume = musicVolumePercent * masterVolumePercent;

		PlayerPrefs.SetFloat ("master vol", masterVolumePercent);
		PlayerPrefs.SetFloat ("sfx vol", sfxVolumePercent);
		PlayerPrefs.SetFloat ("music vol", musicVolumePercent);
		PlayerPrefs.Save ();
	}

	public void PlayMusic(AudioClip clip, float fadeDuration = 1) {
		// 切换到另一个AudioSource，实现双缓冲播放
		activeMusicSourceIndex = 1 - activeMusicSourceIndex;
		musicSources [activeMusicSourceIndex].clip = clip;
		musicSources [activeMusicSourceIndex].Play ();

		StartCoroutine(AnimateMusicCrossfade(fadeDuration));
	}

	public void PlaySound(AudioClip clip, Vector3 pos) {
		if (clip != null) {
			AudioSource.PlayClipAtPoint (clip, pos, sfxVolumePercent * masterVolumePercent);
		}
	}

	public void PlaySound(string soundName, Vector3 pos) {
		PlaySound (library.GetClipFromName (soundName), pos);
	}

	public void PlaySound2D(string soundName) {
		sfx2DSource.PlayOneShot (library.GetClipFromName (soundName), sfxVolumePercent * masterVolumePercent);
	}


	// 双音频源交叉淡入淡出：新音乐音量逐渐增加，旧音乐音量逐渐减少
	private IEnumerator AnimateMusicCrossfade(float duration) {
		float percent = 0;

		while (percent < 1) {
			percent += Time.deltaTime * 1 / duration;
			// 新音乐逐渐变响
			musicSources [activeMusicSourceIndex].volume = Mathf.Lerp (0, musicVolumePercent * masterVolumePercent, percent);
			// 旧音乐逐渐变小
			musicSources [1-activeMusicSourceIndex].volume = Mathf.Lerp (musicVolumePercent * masterVolumePercent, 0, percent);
			yield return null;
		}
	}
}

