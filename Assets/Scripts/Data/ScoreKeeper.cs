using UnityEngine;
using System.Collections;

public class ScoreKeeper : MonoBehaviour {
	public static int score { get; private set; }
	private float lastEnemyKillTime;
	private int streakCount;
	private float streakExpiryTime = 1f;

	private void Start() {
		EventManager.AddListener(GameEventType.EnemyDeath, OnEnemyKilled);
		EventManager.AddListener(GameEventType.PlayerDeath, OnPlayerDeath);
		
		score = 0;
		TriggerScoreChangedEvent();
	}

    private void OnDestroy() {
		EventManager.RemoveListener(GameEventType.EnemyDeath, OnEnemyKilled);
		EventManager.RemoveListener(GameEventType.PlayerDeath, OnPlayerDeath);
	}

    #region 事件处理

	private void OnEnemyKilled(EventData eventData) {
		// 连击系统：在1秒内连续杀敌增加连击数，否则重置
		if (Time.time < lastEnemyKillTime + streakExpiryTime) {
			streakCount++;
		} else {
			streakCount = 0;
		}

		lastEnemyKillTime = Time.time;
		
		// 分数公式：基础分 + 连击奖励，鼓励连续作战
		int scoreIncrease = 3 + 2 * streakCount;
		score += scoreIncrease;
		
		TriggerScoreChangedEvent();
		
		// Debug.Log($"杀死敌人！分数增加 {scoreIncrease}。总分数: {score}。连击: {streakCount}"); // （调试时解除注释）
	}

	private void OnPlayerDeath(EventData eventData) {
		// Debug.Log($"玩家死亡。最终分数: {score}"); // （调试时解除注释）
	}


	private void TriggerScoreChangedEvent() {
		EventData scoreData = EventData.CreateScoreData(score);
		EventManager.TriggerEvent(GameEventType.ScoreChanged, scoreData);
	}

    #endregion
}
