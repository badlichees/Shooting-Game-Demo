using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour {
    #region 组件引用

	public GameObject allUI;
	public Image fadePlane;
	public GameObject gameOverUI;

	public RectTransform newWaveBanner;
	public Text newWaveTitle;
	public Text newWaveEnemyCount;
	public Text scoreUI;
	public Text gameOverScoreUI;
	public RectTransform healthBar;

    #endregion

    #region 私有字段

	private int currentScore = 0;
	private float currentHealth = 100f;
	private float maxHealth = 100f;
	private int currentWave = 0;

    #endregion

    #region Unity生命周期

    private void Awake() {
        // 设置事件监听器
        SetupEventListeners();
    }

    private void Start() {
		allUI.SetActive(true);
		
		// 初始化界面显示
		InitializeUI();
	}

	private void OnDestroy() {
		// 清理事件监听器
		CleanupEventListeners();
	}

    #endregion

    #region 事件管理

	private void SetupEventListeners() {
		EventManager.AddListener(GameEventType.ScoreChanged, OnScoreChanged);
		EventManager.AddListener(GameEventType.HealthChanged, OnHealthChanged);
		EventManager.AddListener(GameEventType.WaveStarted, OnWaveStarted);
		EventManager.AddListener(GameEventType.GameOver, OnGameOver);
		EventManager.AddListener(GameEventType.PlayerSpawn, OnPlayerSpawn);
	}

	private void CleanupEventListeners() {
		EventManager.RemoveListener(GameEventType.ScoreChanged, OnScoreChanged);
		EventManager.RemoveListener(GameEventType.HealthChanged, OnHealthChanged);
		EventManager.RemoveListener(GameEventType.WaveStarted, OnWaveStarted);
		EventManager.RemoveListener(GameEventType.GameOver, OnGameOver);
		EventManager.RemoveListener(GameEventType.PlayerSpawn, OnPlayerSpawn);
	}

	private void InitializeUI() {
		// 初始化分数显示
		UpdateScoreUI(0);
		
		// 初始化健康条（满血状态）
		UpdateHealthBar(100f, 100f);
		
		// 确保游戏结束界面是隐藏的
		gameOverUI.SetActive(false);
		
		// 确保新波次横幅是隐藏的
		newWaveBanner.anchoredPosition = Vector2.up * -170;
	}

    #endregion

    #region 事件处理

	private void OnScoreChanged(EventData eventData) {
		int newScore = eventData.intValue;
		UpdateScoreUI(newScore);
	}

	private void OnHealthChanged(EventData eventData) {
		float currentHealth = eventData.floatValue;
		float maxHealth = eventData.intValue;
		UpdateHealthBar(currentHealth, maxHealth);
	}

	private void OnWaveStarted(EventData eventData) {
		int waveNumber = eventData.intValue;
		int enemyCount = (int)eventData.floatValue;
		ShowNewWaveBanner(waveNumber, enemyCount);
	}

	private void OnGameOver(EventData eventData) {
		bool isVictory = eventData.intValue == 1;
		int finalScore = (int)eventData.floatValue;
		ShowGameOverScreen(isVictory, finalScore);
	}

	private void OnPlayerSpawn(EventData eventData) {
		// 玩家重生时重置界面状态（如果需要的话）
		// Debug.Log("玩家生成 - 界面就绪"); // （调试时解除注释）
	}

    #endregion

    #region 界面更新方法

	private void UpdateScoreUI(int score) {
		currentScore = score;
		scoreUI.text = score.ToString("D6");
	}

	private void UpdateHealthBar(float health, float maxHealth) {
		currentHealth = health;
		this.maxHealth = maxHealth;
		float healthPercent = health / maxHealth;
		healthBar.localScale = new Vector3(healthPercent, 1, 1);
	}

	private void ShowNewWaveBanner(int waveNumber, int enemyCount) {
		currentWave = waveNumber;
		
		string[] numbers = { "一", "二", "三", "四", "五" };
		newWaveTitle.text = "- 第 " + numbers[waveNumber - 1] + " 波 -";
	
		
		string enemyCountString = (enemyCount <= 0) ? "无限" : enemyCount.ToString();
		newWaveEnemyCount.text = "敌人数量: " + enemyCountString;

		StopCoroutine("AnimateNewWaveBanner");
		StartCoroutine("AnimateNewWaveBanner");
	}

	private void ShowGameOverScreen(bool isVictory, int finalScore) {
		Cursor.visible = true;
		
		// 设置游戏结束界面的分数显示
		gameOverScoreUI.text = finalScore.ToString("D6");
		
		// 可以根据胜负状态显示不同信息
		if (isVictory) {
			// Debug.Log("胜利！所有波次完成！"); // （调试时解除注释）
		} else {
			// Debug.Log("游戏结束！玩家死亡。"); // （调试时解除注释）
		}
		
		StartCoroutine(Fade(Color.clear, new Color(0, 0, 0, 0.95f), 1));
		
		// 隐藏游戏界面元素
		scoreUI.gameObject.SetActive(false);
		healthBar.transform.parent.gameObject.SetActive(false);
		
		// 显示游戏结束界面
		gameOverUI.SetActive(true);
	}

    #endregion

    #region 界面动画

	// 新波次提示动画：从屏幕下方滑入，停留一段时间后滑出
	private IEnumerator AnimateNewWaveBanner() {
		float delayTime = 1.5f;  // 停留时间
		float speed = 3f;        // 动画速度
		float animatePercent = 0;
		int dir = 1;             // 动画方向：1=入场，-1=退场

		float endDelayTime = Time.time + 1 / speed + delayTime;

		while (animatePercent >= 0) {
			animatePercent += Time.deltaTime * speed * dir;

			// 入场完成后等待一段时间再退场
			if (animatePercent >= 1) {
				animatePercent = 1;
				if (Time.time > endDelayTime) {
					dir = -1;  // 开始退场动画
				}
			}

			// 垂直位置插值：-170(隐藏)到 -10(显示，贴近血条上方)
			newWaveBanner.anchoredPosition = Vector2.up * Mathf.Lerp(-170, -10, animatePercent);
			yield return null;
		}
	}
		
	private IEnumerator Fade(Color from, Color to, float time) {
		float speed = 1 / time;
		float percent = 0;

		while (percent < 1) {
			percent += Time.deltaTime * speed;
			fadePlane.color = Color.Lerp(from, to, percent);
			yield return null;
		}
	}

    #endregion

    #region 输入处理

	// 界面按钮回调 - 开始新游戏
	public void StartNewGame() {
		SceneManager.LoadScene("Game");
	}

	// 界面按钮回调 - 返回主菜单
	public void ReturnToMainMenu() {
		SceneManager.LoadScene("Menu");
	}

    #endregion
}
