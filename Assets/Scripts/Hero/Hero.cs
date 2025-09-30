using UnityEngine;

public class Hero : MonoBehaviour
{
    [SerializeField] private Collector _collector;

    private int _money = 0;

    private void OnEnable()
    {
        _collector.MoneyIncreased += IncreaseMoney;
    }

    private void OnDisable()
    {
        _collector.MoneyIncreased -= IncreaseMoney;
    }

    private void IncreaseMoney()
    {
        _money++;
    }
}