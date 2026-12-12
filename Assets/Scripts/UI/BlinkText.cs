
using UnityEngine;
using TMPro;

public class BlinkText : MonoBehaviour
{
    public TMP_Text text;
    public float speed = 1.5f;

    void Update()
    {
        float alpha = Mathf.PingPong(Time.time * speed, 1f);
        text.alpha = alpha;
    }
}
