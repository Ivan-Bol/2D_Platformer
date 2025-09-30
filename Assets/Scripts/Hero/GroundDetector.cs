using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    private int _enterCount;

    public bool IsGround { get; private set; }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _enterCount++;

        if (_enterCount > 0)
            IsGround = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        IsGround = false;
    }
}