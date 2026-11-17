using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform playerStartPosition;
    public void MovePlayerToStart()
    {
        PlayerController.Instance.transform.position = playerStartPosition.position;
    }
    public void Activate()
    {
        gameObject.SetActive(true);
        MovePlayerToStart();
    }
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
