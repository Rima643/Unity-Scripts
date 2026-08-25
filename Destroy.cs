using UnityEngine;

public class Destroy : MonoBehaviour
{
    void Start() // Вызывается один раз в начале игры
    {
        Destroy(gameObject); // Уничтожает объект, к которому прикреплён скрипт
    }
}
