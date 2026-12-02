using UnityEngine;
using UnityEngine.Tilemaps;

public class GlitchShelf : MonoBehaviour
{
    private TilemapRenderer tilemapRenderer;

    public float glitchSpeed = 0.15f;
    private float timer;

    void Start()
    {
        tilemapRenderer = GetComponent<TilemapRenderer>();
        tilemapRenderer.enabled = true;
        timer = glitchSpeed;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            tilemapRenderer.enabled = !tilemapRenderer.enabled;
            timer = glitchSpeed;
        }
    }
}