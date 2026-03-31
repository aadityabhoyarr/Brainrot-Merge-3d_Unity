using UnityEngine;

public class PowerUpButtonUI : MonoBehaviour
{
    public AimAndShoot aimAndShootScript;
    public GameObject powerUpPrefabToSpawn;

    public void OnClick_SpawnMyPowerUp()
    {
        if (aimAndShootScript != null && powerUpPrefabToSpawn != null)
        {
            aimAndShootScript.LoadPowerUp(powerUpPrefabToSpawn);
        }
    }
}