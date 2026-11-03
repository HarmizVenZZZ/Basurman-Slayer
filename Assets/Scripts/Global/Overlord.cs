using UnityEngine;
using UnityEngine.SceneManagement;

public class Overlord : MonoBehaviour
{
    public EnemyDataId enemyId;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (enemyId != EnemyDataId.Noone)
            {
                EnemyController.Spawn(PlayerController.Instance.transform.position, enemyId);
            }
        }
    }
}
