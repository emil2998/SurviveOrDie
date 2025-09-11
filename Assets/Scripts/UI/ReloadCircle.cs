using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReloadCircle : MonoBehaviour
{
    [SerializeField] private Image reloadCircle;
    [SerializeField] private CanvasGroup canvasGroup;
 
    private void Start()
    {      
        canvasGroup.alpha = 0f;
    }
    public void StartReload(float time)
    {
       StartCoroutine(ReloadProgress(time));
    }

    private IEnumerator ReloadProgress(float reloadTime)
    {
        canvasGroup.alpha = 1f;
        reloadCircle.fillAmount = 0f;
        float elapsed = 0f;

        while (elapsed < reloadTime)
        {
            elapsed += Time.deltaTime;
            reloadCircle.fillAmount = Mathf.Clamp01(elapsed / reloadTime);
            yield return null;
        }

        reloadCircle.fillAmount = 1f;
        canvasGroup.alpha = 0f;
    }
}
