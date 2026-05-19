using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    private IKitchenObjectPlayer player;

    private void Awake()
    {
        player = GetComponent<IKitchenObjectPlayer>();
    }

    private void Update()
    {
        // Логику звуков шагов можно добавить позже
        if (player != null && player.IsWalking())
        {
            // Например: SoundManager.Instance.PlayFootstepSound(player.transform.position);
        }
    }
}
