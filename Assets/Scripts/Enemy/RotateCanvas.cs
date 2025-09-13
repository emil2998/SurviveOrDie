using UnityEngine;

public class RotateCanvas : MonoBehaviour
{
    [SerializeField] private GameObject healthCanvas;
    private PlayerHP player;
    private void Awake()
    {
        player = FindAnyObjectByType<PlayerHP>();
    }

    private void Update()
    {
        healthCanvas.transform.LookAt(player.gameObject.transform.position);
    }
}
