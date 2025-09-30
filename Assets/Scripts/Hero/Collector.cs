using System;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public event Action MoneyIncreased;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Coin>(out _))
        {
            Destroy(collision.gameObject);
            MoneyIncreased?.Invoke();
        }
    }
}