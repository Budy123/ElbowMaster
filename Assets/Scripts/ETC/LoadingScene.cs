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
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float timer = 0;

        while (!operation.isDone)
        {
            timer += Time.deltaTime;
            yield return null;

            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
                GameManager.Instance.sceneIsLoading = false;
                yield break;
            }
        }
    }
}
