using UnityEngine;
using System.Collections;

public class MuzzleFlash : MonoBehaviour {

	public GameObject flashHolder;
	public Sprite[] flashSprites;
	public SpriteRenderer[] spriteRenderers;
	
	[Header("Dynamic Material Effects")]
	public Material flashMaterial;
	public Color[] flashColors = {Color.white, Color.yellow, Color.red};
	public float maxEmissionIntensity = 2f;

	public float flashTime;

	void Start() {
		Deactivate();
	}

	public void Activate() {
		flashHolder.SetActive(true);

		int flashSpriteIndex = Random.Range(0, flashSprites.Length);
		Color randomFlashColor = flashColors[Random.Range(0, flashColors.Length)];
		
		for (int i =0; i < spriteRenderers.Length; i ++) {
			spriteRenderers[i].sprite = flashSprites[flashSpriteIndex];
			
			// 动态材质修改实现枪口闪光效果
			if (flashMaterial != null) {
				Material dynamicMaterial = new Material(flashMaterial);
				dynamicMaterial.SetColor("_EmissionColor", randomFlashColor * maxEmissionIntensity);
				dynamicMaterial.SetFloat("_EmissionIntensity", maxEmissionIntensity);
				spriteRenderers[i].material = dynamicMaterial;
			}
		}

		StartCoroutine(FadeFlashEffect());
		Invoke("Deactivate", flashTime);
	}

	void Deactivate() {
		flashHolder.SetActive(false);
	}
	
	// 枪口闪光的发光强度逐渐衰减效果，模拟真实火光
	IEnumerator FadeFlashEffect() {
		float percent = 0;
		float fadeSpeed = 1f / flashTime;
		
		while (percent < 1) {
			percent += Time.deltaTime * fadeSpeed;
			// 发光强度从最大值线性递减到零
			float intensity = Mathf.Lerp(maxEmissionIntensity, 0, percent);
			
			// 更新所有闪光精灵的材质参数
			for (int i = 0; i < spriteRenderers.Length; i++) {
				if (spriteRenderers[i].material != null) {
					spriteRenderers[i].material.SetFloat("_EmissionIntensity", intensity);
				}
			}
			
			yield return null;
		}
	}
}
