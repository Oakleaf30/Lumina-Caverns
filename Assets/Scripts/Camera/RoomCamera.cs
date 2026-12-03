using UnityEngine;

public class RoomCamera : MonoBehaviour
{
    [SerializeField] private GameObject bg;

    public void MoveToRoom(Vector3 roomCenter)
    {
        transform.position = new Vector3(roomCenter.x - 0.5f, roomCenter.y - 0.5f, -10f);
        bg.transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }
}