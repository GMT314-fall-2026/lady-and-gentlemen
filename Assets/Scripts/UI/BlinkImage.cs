
using UnityEngine;
using UnityEngine.UI;

public class BlinkImage : MonoBehaviour
{
    public Image image;
    public float speed = 1.5f;

    void Update()
    {
        float alpha = Mathf.PingPong(Time.time * speed, 1f);
        image.color = new Color(
            image.color.r,
            image.color.g,
            image.color.b,
            alpha
        );
    }
}
