using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    public Room[] roomPrefabs = new Room[0];
    public List<Room> roomCreated = new List<Room>();
    public Room roomActive = null;
    public void CreateRoom(int index)
    {
        Room room = Instantiate(roomPrefabs[0]);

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
