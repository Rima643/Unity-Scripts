using UnityEngine;

public class RotateObject : MonoBehaviour
{
    void Update() // Вызывается каждый кадр
    {
        transform.Rotate(0, 1, 0); // Вращает объект вокруг оси Y
    }
}