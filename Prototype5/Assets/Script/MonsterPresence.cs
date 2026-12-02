using UnityEngine;
using UnityEngine.Tilemaps;

public class MonsterPresence : MonoBehaviour
{
    public Tilemap groundTilemap;
    public Transform player;
    public float detectionRange = 6f;

    private SpriteRenderer ghostRenderer;
    private float timer;
    private bool isMonsterPresent;

    void Start()
    {
        ghostRenderer = GetComponent<SpriteRenderer>();
        ghostRenderer.enabled = false;

        timer = Random.Range(5f, 20f);
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            isMonsterPresent = true;
            ghostRenderer.enabled = true;
        }
        else
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                isMonsterPresent = !isMonsterPresent;
                ghostRenderer.enabled = isMonsterPresent;

                timer = Random.Range(5f, 20f);
            }
        }
    }
}