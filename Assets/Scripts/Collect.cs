using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;

    void OnTriggerEnter(Collider other)
    {
        // ���������, ��� ��� �����
        if (other.TryGetComponent<PlayerController>(out var player))
        {
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.AddCoins(coinValue);
            }

            // ���������� ������� ������
            Destroy(gameObject);
        }
    }
}