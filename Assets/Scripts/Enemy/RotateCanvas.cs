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
        Vector3 direction = player.transform.position - healthCanvas.transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            healthCanvas.transform.rotation = Quaternion.LookRotation(direction);
        }
 
    }
}
