using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    public RoomExitCondition exitCondition;
    public Transform playerStartPosition;
    public RoomExit[] exits = new RoomExit[0];
    public NavMeshSurface navMesh;
    public RoomMarker[] markers = new RoomMarker[0];
    public GameObject[] exitsObjects = new GameObject[0];
    void Start()
    {
        if (exitCondition.isOpen)
        {
            OpenExits();
        }
        else
        {
            exitCondition.room = this;
            exitCondition.Init();
            exitCondition.onOpen.AddListener(OpenExits);
        }
    }
    public void DeployMarkers()
    {
        if (markers != null)
        {
            foreach (RoomMarker marker in markers)
            {
                if (marker.gameObject.activeInHierarchy) marker.Deploy(this);
            }
            markers = null;
        }
    }
    public void OpenExits()
    {
        foreach (GameObject obj in exitsObjects)
        {
            obj.SetActive(false);
        }
        UpdateNavMesh();
        exitCondition.Stop();
    }
    public void CloseExits()
    {
        foreach (GameObject obj in exitsObjects)
        {
            obj.SetActive(true);
        }
        UpdateNavMesh();
    }
    //
    public List<EnemyController> enemies = new List<EnemyController>();
    public UnityEvent onEnemyRemove = new UnityEvent();
    public void AddEnemy(EnemyController enemy)
    {
        enemies.Add(enemy);
    }
    public void RemoveEnemy(EnemyController enemy)
    {
        if (enemies.Remove(enemy))
        {
            onEnemyRemove.Invoke();
        }
    }
    public void UpdateNavMesh()
    {
        navMesh.BuildNavMesh();
    }
    public void MovePlayerToStart()
    {
        if (PlayerController.Instance)
        PlayerController.Instance.agent.Warp(playerStartPosition.position);
    }
    public void Activate()
    {
        gameObject.SetActive(true);
    }
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
