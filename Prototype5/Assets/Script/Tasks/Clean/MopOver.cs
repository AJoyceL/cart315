using UnityEngine;
using UnityEngine.InputSystem;

public class MopOver : MonoBehaviour
{
    private bool playerOver;

    public GameObject mopUI;
    public AudioSource mopPickupSound;
    public Transform player;

    public static bool hasMop = false;

    private SpriteRenderer mopRenderer;
    private Collider2D mopCollider;

    void Start()
    {
        hasMop = false;
        mopUI.SetActive(false);

        mopRenderer = GetComponent<SpriteRenderer>();
        mopCollider = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;
            Keybinds.mopKey();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = false;
            Keybinds.clearKey();
        }
    }

    void Update()
    {
        if (playerOver && Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            hasMop = true;
            mopUI.SetActive(true);
            mopPickupSound.Play();

            mopCollider.enabled = false;
            mopRenderer.enabled = false;


            Debug.Log("Mop picked up!");
        }

        if(Keyboard.current != null && Keyboard.current.tabKey.isPressed && !playerOver && hasMop)
        {
            mopUI.SetActive(false);
            hasMop = false;
            mopPickupSound.Play();

            transform.position = player.position;

            mopRenderer.enabled = true;
            mopCollider.enabled = true;

            Debug.Log("Mop put away!");
            
        }
    }
}