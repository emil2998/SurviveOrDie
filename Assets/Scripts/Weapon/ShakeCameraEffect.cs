using System.Collections;
using Unity.Cinemachine;

using UnityEngine;

public class ShakeCameraEffect : MonoBehaviour
{
   [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private float shakeAmplitude = 0.05f;  
    [SerializeField] private float shakeDuration = 0.08f;
     private CinemachineBasicMultiChannelPerlin perlin;
    private Coroutine currentShake;
    private void Awake()
    {
       
        perlin = cinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }
    public void Shake()
    {
         if (currentShake != null)
            StopCoroutine(currentShake);

        currentShake = StartCoroutine(ShakeCamera());
    }

    private IEnumerator ShakeCamera()
    {
        float elapsed = 0f;
        float originalAmplitude = perlin.AmplitudeGain;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            // Smooth fade-out
            perlin.AmplitudeGain = Mathf.Lerp(shakeAmplitude, 0f, elapsed / shakeDuration);
            yield return null;
        }

        perlin.AmplitudeGain = 0f;
        currentShake = null;
    }

}
