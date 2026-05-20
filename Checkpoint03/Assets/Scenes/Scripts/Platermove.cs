using UnityEngine;

public class Platermove : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float inputname;
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        transform.Translate(x / 8, 0.0f, 0.0f);
    }


}