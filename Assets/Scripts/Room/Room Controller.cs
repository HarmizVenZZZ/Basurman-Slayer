using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    public Room[] roomPrefabs = new Room[0];
    public List<Room> roomCreated = new List<Room>();
    public Room roomActive = null;
    public int initRoomIndex = 0;
    // Init
    public GameObject[] prefabsToInit = new GameObject[0];
    void Init()
    {
        foreach (GameObject obj in prefabsToInit)
        {
            Instantiate(obj);
        }
    }
    //
    public Room CreateRoom(int index)
    {
        Room room = Instantiate(roomPrefabs[0]);
        room.Deactivate();
        return room;
    }
    public void DeactivateCurrentRoom()
    {
        if (roomActive)
        {
            roomActive.Deactivate();
            roomActive = null;
        }
    }
    public void ActivateRoom(Room room)
    {
        DeactivateCurrentRoom();
        room.Activate();
        roomActive = room;
    }
    void Start()
    {
        Room room = CreateRoom(initRoomIndex);
        ActivateRoom(room);
        Init();
        PlayerController.Instance.agent.enabled = true;
        room.MovePlayerToStart();
        if (!CameraController.MoveToPlayer())
        {
            CameraController.startPosition = PlayerController.GetPosition();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
