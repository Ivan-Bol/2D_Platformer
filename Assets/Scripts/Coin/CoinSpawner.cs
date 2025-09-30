using UnityEngine;
using System.Collections.Generic;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private Coin _coinPrefab;

    private void Start()
    {
        if (_spawnPoints.Count > 0)
        {
            for (int i = 0; i < _spawnPoints.Count; i++)
                Spawn(_spawnPoints[i].position);
        }
    }

    private void Spawn(Vector2 position)
    {
        Coin coin = Instantiate(_coinPrefab);
        coin.ReceivePosition(position);
    }
}