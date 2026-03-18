using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Febucci.UI;
using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
    [SerializeField]
    private GameObject[] dialogue;

    [SerializeField]
    private float waitTimeAfterTyping = 3f;

    [SerializeField]
    private Image imageUI;

    [SerializeField]
    private Sprite[] images;

    [SerializeField]
    private string nextSceneName;

    [SerializeField]
    private float sceneChangeDelay = 2f;

    int imageIndex;
    int lineIndex;
    
    [SerializeField]
    private SceneFader sceneFader;

    public void NextImage()
    {
        StartCoroutine(ProgressImage());
    }

    public void ChangeScene() 
    {
        StartCoroutine(SceneChangeCoroutine());
    }

    public IEnumerator SceneChangeCoroutine()
    {
        yield return new WaitForSeconds(sceneChangeDelay);
        StartCoroutine(sceneFader.FadeAndLoadScene(SceneFader.FadeDirection.In, nextSceneName));
    }

    public void ProgressDialogue() 
    {
        //yield return new WaitForSeconds(waitTimeAfterTyping);

        if (lineIndex < dialogue.Length) 
        {
            dialogue[lineIndex].SetActive(false);
            lineIndex++;
            dialogue[lineIndex].SetActive(true);
        }
    }

    private IEnumerator ProgressImage()
    {
        yield return new WaitForSeconds(waitTimeAfterTyping);
        
        if (images.Length == 0) yield break;

        yield return StartCoroutine(sceneFader.Fade(SceneFader.FadeDirection.In));

        imageIndex = (imageIndex + 1) % images.Length;
        
        if (images.Length != 0)
            imageUI.sprite = images[imageIndex];
        
        ProgressDialogue();

        yield return StartCoroutine(sceneFader.Fade(SceneFader.FadeDirection.Out));
    }

    private IEnumerator FadeImage(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        Color color = imageUI.color;
        float fadeDuration = 1f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            color.a = alpha;
            imageUI.color = color;
            yield return null;
        }

        color.a = endAlpha;
        imageUI.color = color;
    }
}
