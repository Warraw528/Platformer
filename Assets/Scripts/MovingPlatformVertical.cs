using UnityEngine;

public class MovingPlatformVertical : MonoBehaviour
{
    public float Speed = 2f;
    public float Distance = 3f;

    private Vector3 startPosition;

    void Start()
    {
        // Сохраняем начальную позицию платформы
        startPosition = transform.position;
    }

    void Update()
    {
        // Движение вверх-вниз по синусоиде от начальной позиции
        float movement = Mathf.Sin(Time.time * Speed) * Distance;
        transform.position = startPosition + new Vector3(0, movement, 0);
    }
}
