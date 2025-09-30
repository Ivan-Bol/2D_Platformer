using UnityEngine;

public class Coin : MonoBehaviour
{
    public void ReceivePosition(Vector2 position)
    {
        transform.position = position;
    }
}