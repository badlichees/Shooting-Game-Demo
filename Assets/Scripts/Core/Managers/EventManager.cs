using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameEventType {
    // 实体事件
    EntityDeath,
    PlayerDeath,
    EnemyDeath,
    PlayerSpawn,
    EnemySpawn,

    // 武器事件
    WeaponFired,
    WeaponReloadStart,
    WeaponReloadComplete,
    WeaponAmmoChanged, // 实际弹药数据的变化
    WeaponEquipped,

    // 游戏状态事件
    WaveStarted,
    WaveCompleted,
    GameStart,
    GameOver,

    // 音频事件
    PlaySound2D,
    PlaySound3D,
    PlayMusic,
    StopMusic,

    // 界面事件
    ScoreChanged,
    HealthChanged,
    AmmoChanged // 界面数字的变化
}

public class EventManager : MonoBehaviour {
    #region 单例模式

    private static EventManager _instance; // 单例

    // 全局触发点
    public static EventManager Instance {
        get {
            if (_instance == null) {
                _instance = FindObjectOfType<EventManager>();
                if (_instance == null) {
                    GameObject go = new GameObject("EventManager");
                    _instance = go.AddComponent<EventManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    #endregion

    // 用于存储事件的字典（一种事件类型对应一种数据结构）
    private Dictionary<GameEventType, Action<EventData>> _eventDictionary; 

    #region Unity生命周期

    private void Awake() {
        if (_instance != null && _instance != this) {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeEventDictionary();
    }

    private void OnDestroy() {
        if (_instance == this) {
            // 清理所有事件监听
            if (_eventDictionary != null) {
                var keys = new List<GameEventType>(_eventDictionary.Keys);
                foreach (var eventType in keys) {
                    _eventDictionary[eventType] = null;
                }
                _eventDictionary.Clear();
            }
            _instance = null;
        }
    }

    #endregion


    #region 事件管理方法

    // 初始化所有事件类型
    private void InitializeEventDictionary() {
        _eventDictionary = new Dictionary<GameEventType, Action<EventData>>();

        foreach (GameEventType eventType in Enum.GetValues(typeof(GameEventType))) {
            _eventDictionary[eventType] = null;
        }
    }

    // 添加事件监听（如果事件类型不存在，则创建一个新的字典条目）
    public static void AddListener(GameEventType eventType, Action<EventData> listener) {
        if (Instance._eventDictionary.ContainsKey(eventType)) {
            Instance._eventDictionary[eventType] += listener;
        } else {
            Instance._eventDictionary[eventType] = listener;
        }
    }

    // 移除事件监听
    public static void RemoveListener(GameEventType eventType, Action<EventData> listener) {
        if (Instance._eventDictionary.ContainsKey(eventType)) {
            Instance._eventDictionary[eventType] -= listener;
        }
    }

    // 触发事件
    public static void TriggerEvent(GameEventType eventType, EventData eventData) {
        if (Instance._eventDictionary.ContainsKey(eventType) && Instance._eventDictionary[eventType] != null) {
            Instance._eventDictionary[eventType].Invoke(eventData); // 键找到事件类型，值取出对应的回调函数并调用
        }
    }

    #endregion
}
