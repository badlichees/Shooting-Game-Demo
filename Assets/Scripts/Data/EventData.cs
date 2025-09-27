using UnityEngine;

[System.Serializable]
public class EventData {
    #region 公共变量
    
    public GameEventType eventType;
    public Vector3 position;
    public GameObject sourceObject;
    public GameObject targetObject;
    public float floatValue;
    public int intValue;
    public string stringValue;
    public Color colorValue;

    #endregion

    #region 事件数据

    // 实体死亡数据
    public static EventData CreateEntityDeathData(Vector3 deathPosition,
                                                  GameObject entity,
                                                  GameObject killer = null) {
        return new EventData() {
            eventType = GameEventType.EntityDeath,
            position = deathPosition,
            sourceObject = entity,
            targetObject = killer
        };
    }

    // 武器开火事件数据
    public static EventData CreateWeaponFiredData(Vector3 firePosition,
                                                  GameObject weapon,
                                                  int ammoCount) {
        return new EventData() {
            eventType = GameEventType.WeaponFired,
            position = firePosition,
            sourceObject = weapon,
            intValue = ammoCount
        };
    }

    // 武器换弹开始事件数据
    public static EventData CreateWeaponReloadStartData(GameObject weapon, float reloadTime) {
        return new EventData { 
            eventType = GameEventType.WeaponReloadStart,
            sourceObject = weapon,
            floatValue = reloadTime
        };
    }

    // 武器换弹完成事件数据
    public static EventData CreateWeaponReloadCompleteData(GameObject weapon, int newAmmoCount) {
        return new EventData { 
            eventType = GameEventType.WeaponReloadComplete,
            sourceObject = weapon,
            intValue = newAmmoCount
        };
    }

    // 武器弹药变化事件数据（用于界面更新）
    public static EventData CreateAmmoChangedData(GameObject weapon, int currentAmmo, int maxAmmo) {
        return new EventData { 
            eventType = GameEventType.AmmoChanged,
            sourceObject = weapon,
            intValue = currentAmmo,
            floatValue = maxAmmo
        };
    }

    // 武器装备事件数据
    public static EventData CreateWeaponEquippedData(GameObject weapon, string weaponName) {
        return new EventData {
            eventType = GameEventType.WeaponEquipped,
            sourceObject = weapon,
            stringValue = weaponName
        };
    }

    // 三维音频事件数据
    public static EventData CreateSound3DData(string soundName, 
                                              Vector3 soundPosition) {
        return new EventData {
            eventType = GameEventType.PlaySound3D,
            position = soundPosition,
            stringValue = soundName
        };
    }

    // 二维音频事件数据
    public static EventData CreateSound2DData(string soundName) {
        return new EventData {
            eventType = GameEventType.PlaySound2D,
            stringValue = soundName
        };
    }

    // 波次开始事件数据
    public static EventData CreateWaveStartData(int waveNumber, int enemyCount) {
        return new EventData {
            eventType = GameEventType.WaveStarted,
            intValue = waveNumber,
            floatValue = enemyCount
        };
    }

    // 波次完成事件数据
    public static EventData CreateWaveCompleteData(int waveNumber) {
        return new EventData {
            eventType = GameEventType.WaveCompleted,
            intValue = waveNumber
        };
    }

    // 游戏状态事件数据（兼容旧的方法）
    public static EventData CreateWaveData(int waveNumber) {
        return new EventData {
            eventType = GameEventType.WaveStarted,
            intValue = waveNumber
        };
    }

    // 游戏结束事件数据
    public static EventData CreateGameOverData(bool isVictory, int finalScore = 0) {
        return new EventData {
            eventType = GameEventType.GameOver,
            intValue = isVictory ? 1 : 0,
            floatValue = finalScore
        };
    }

    // 数值变化事件数据
    public static EventData CreateScoreData(int score) {
        return new EventData {
            eventType = GameEventType.ScoreChanged,
            intValue = score
        };
    }

    // 玩家生成事件数据
    public static EventData CreatePlayerSpawnData(Vector3 spawnPosition, GameObject player) {
        return new EventData {
            eventType = GameEventType.PlayerSpawn,
            position = spawnPosition,
            sourceObject = player
        };
    }

    // 敌人生成事件数据
    public static EventData CreateEnemySpawnData(Vector3 spawnPosition, GameObject enemy) {
        return new EventData {
            eventType = GameEventType.EnemySpawn,
            position = spawnPosition,
            sourceObject = enemy
        };
    }

    // 健康值变化事件数据
    public static EventData CreateHealthChangedData(GameObject entity, float currentHealth, float maxHealth) {
        return new EventData {
            eventType = GameEventType.HealthChanged,
            sourceObject = entity,
            floatValue = currentHealth,
            intValue = (int)maxHealth
        };
    }

    #endregion
}
