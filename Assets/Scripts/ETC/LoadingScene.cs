using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour
{
    private void Awake()
    {
		if (GameManager.Instance.fade == null)
			GameManager.Instance.GetPlayer();
		GameManager.Instance.fade.SetAlpha(1f);
	}

    private void Start()
    {
		StartCoroutine(MoveToNextScene(GameManager.NextScene));
    }

	private IEnumerator MoveToNextScene(string sceneName)
	{
		
		GameManager.Instance.fade.FadeOut();
		AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
		//yield return new WaitForSeconds(fade.fadeDuration);
		operation.allowSceneActivation = false;

		float timer = 0;
		while (timer <= GameManager.Instance.fade.fadeDuration && !operation.isDone)
		{
			timer += Time.deltaTime;
			yield return null;
		}
		operation.allowSceneActivation = true;

		GameManager.Instance.fade.FadeIn();
	}
}
