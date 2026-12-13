using UnityEngine;
using UnityEngine.SceneManagement;

public class Overlord : MonoBehaviour
{
    public string enemyId = "skelet.sword";
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            EnemyData data = EnemyData.GetById(enemyId);
            if (data != null)
            {
                EnemyController.Spawn(PlayerController.Instance.transform.position, enemyId);
            }
        }
    }
}
