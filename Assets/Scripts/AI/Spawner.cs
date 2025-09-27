using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour {
    #region 公共字段

    public bool devMode;
	public Wave[] waves;
	public Enemy enemy;

	#endregion

	#region 私有字段

	private LivingEntity playerEntity;
	private Transform playerT;
	private Wave currentWave;
	private int currentWaveNumber;
	private int enemiesRemainingToSpawn;
	private int enemiesRemainingAlive;
	private float nextSpawnTime;
	private MapGenerator map;
	private float timeBetweenCampingChecks = 2;
	private float campThresholdDistance = 1.5f;
	private float nextCampCheckTime;
	private Vector3 campPositionOld;
	private bool isCamping;
	private bool isDisabled;

    #endregion


    #region Unity生命周期

    private void Start() {
		playerEntity = FindObjectOfType<Player>();
		playerT = playerEntity.transform;

		nextCampCheckTime = timeBetweenCampingChecks + Time.time;
		campPositionOld = playerT.position;

		// 设置事件监听器
		SetupEventListeners();

		map = FindObjectOfType<MapGenerator>();
		NextWave();
	}

	private void Update() {
		if (!isDisabled) {
			if (Time.time > nextCampCheckTime) {
				nextCampCheckTime = Time.time + timeBetweenCampingChecks;

				isCamping = (Vector3.Distance(playerT.position, campPositionOld) < campThresholdDistance);
				campPositionOld = playerT.position;
			}

			if ((enemiesRemainingToSpawn > 0 || currentWave.infinite) && Time.time > nextSpawnTime) {
				enemiesRemainingToSpawn--;
				nextSpawnTime = Time.time + currentWave.timeBetweenSpawns;

				StartCoroutine("SpawnEnemy");
			}
		}

		if (devMode) {
			if (Input.GetKeyDown(KeyCode.Return)) {
				StopCoroutine("SpawnEnemy");
				foreach (Enemy enemy in FindObjectsOfType<Enemy>()) {
					GameObject.Destroy(enemy.gameObject);
				}
				NextWave();
			}
		}
	}

    private void OnDestroy() {
		// 清理所有事件监听器
        EventManager.RemoveListener(GameEventType.PlayerDeath, OnPlayerDeath);
		EventManager.RemoveListener(GameEventType.EnemyDeath, OnEnemyDeath);
    }

    #endregion

    #region 事件管理

	private void SetupEventListeners() {
		EventManager.AddListener(GameEventType.PlayerDeath, OnPlayerDeath);
		EventManager.AddListener(GameEventType.EnemyDeath, OnEnemyDeath);
	}

    #endregion

    #region 敌人生成

    private IEnumerator SpawnEnemy() {
		float spawnDelay = 1;
		float tileFlashSpeed = 4;

		Transform spawnTile = map.GetRandomOpenTile();
		if (isCamping) {
			spawnTile = map.GetTileFromPosition(playerT.position);
		}
		Material tileMat = spawnTile.GetComponent<Renderer>().material;
		Color initialColour = Color.white;
		Color flashColour = Color.red;
		float spawnTimer = 0;

		while (spawnTimer < spawnDelay) {

			tileMat.color = Color.Lerp(initialColour,flashColour, Mathf.PingPong(spawnTimer * tileFlashSpeed, 1));

			spawnTimer += Time.deltaTime;
			yield return null;
		}

		Enemy spawnedEnemy = Instantiate(enemy, spawnTile.position + Vector3.up, Quaternion.identity) as Enemy;
		spawnedEnemy.SetCharacteristics(currentWave.moveSpeed, currentWave.hitsToKillPlayer, currentWave.enemyHealth, currentWave.skinColour);
		
		tileMat.color = initialColour;
	}

    #endregion

    #region 事件处理

	private void OnPlayerDeath(EventData eventData) {
		isDisabled = true;
		
		// 玩家死亡，触发游戏失败事件
		int finalScore = ScoreKeeper.score;
		EventData gameOverData = EventData.CreateGameOverData(false, finalScore);
		EventManager.TriggerEvent(GameEventType.GameOver, gameOverData);
		
		// Debug.Log($"玩家死亡！游戏结束！最终分数: {finalScore}"); // （调试时解除注释）
	}

	private void OnEnemyDeath(EventData eventData) {
		enemiesRemainingAlive --;

		// Debug.Log($"敌人死亡。剩余存活: {enemiesRemainingAlive}"); // （调试时解除注释）

		if (enemiesRemainingAlive == 0) {
			StartCoroutine(CompleteWaveAfterDelay());
		}
	}

    #endregion

    #region 波次管理

	private IEnumerator CompleteWaveAfterDelay() {
		// 稍等片刻让死亡动画播放完成
		yield return new WaitForSeconds(1f);
		
		if (currentWaveNumber > 0) {
			// 触发波次完成事件
			EventData waveCompleteData = EventData.CreateWaveCompleteData(currentWaveNumber);
			EventManager.TriggerEvent(GameEventType.WaveCompleted, waveCompleteData);
			
			EventData soundData = EventData.CreateSound2DData("Level Complete");
			EventManager.TriggerEvent(GameEventType.PlaySound2D, soundData);
		}
		
		NextWave();
	}

    private void ResetPlayerPosition() {
		playerT.position = map.GetTileFromPosition(Vector3.zero).position + Vector3.up * 3;
	}

	private void NextWave() {
		currentWaveNumber ++;

		if (currentWaveNumber - 1 < waves.Length) {
			currentWave = waves[currentWaveNumber - 1];

			enemiesRemainingToSpawn = currentWave.enemyCount;
			enemiesRemainingAlive = enemiesRemainingToSpawn;

			// 触发新波次开始事件
			EventData waveData = EventData.CreateWaveStartData(currentWaveNumber, enemiesRemainingToSpawn);
			EventManager.TriggerEvent(GameEventType.WaveStarted, waveData);

			ResetPlayerPosition();
			
			// Debug.Log($"第 {currentWaveNumber} 波开始！待生成敌人数: {enemiesRemainingToSpawn}"); // （调试时解除注释）
		} else {
			// 所有波次完成，触发游戏胜利事件
			int finalScore = ScoreKeeper.score;
			EventData gameOverData = EventData.CreateGameOverData(true, finalScore);
			EventManager.TriggerEvent(GameEventType.GameOver, gameOverData);
			
			// Debug.Log($"所有波次完成！胜利！最终分数: {finalScore}"); // （调试时解除注释）
			isDisabled = true;
		}
	}

    #endregion

	[System.Serializable]
	public class Wave {
		public bool infinite;
		public int enemyCount;
		public float timeBetweenSpawns;

		public float moveSpeed;
		public int hitsToKillPlayer;
		public float enemyHealth;
		public Color skinColour;
	}

}
