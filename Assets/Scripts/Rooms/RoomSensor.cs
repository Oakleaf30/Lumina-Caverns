using UnityEngine;

public class RoomSensor : MonoBehaviour
{
    private Room parentRoom;

    private void Awake()
    {
        parentRoom = GetComponentInParent<Room>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovement playerM = collision.GetComponent<PlayerMovement>();
            playerM.UpdateCurrentRoom(parentRoom.RoomID);

            PlayerHealth playerH = collision.GetComponent<PlayerHealth>();
            playerH.liquidTilemap = parentRoom.GetTileMap("Water");
        }
    }
}