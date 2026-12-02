using UnityEngine;
using TMPro;

public class Keybinds : MonoBehaviour
{
    public TMP_Text KeysText;
    private static string keybindsText = "";

    // [SerializeField] private Vector3 offset;
    // [SerializeField] private float damping = 0.1f;
    // public Transform target;

    // private Vector3 vel = Vector3.zero;

    void Start()
    {
        KeysText.text = keybindsText;
    }

    void Update()
    {
        KeysText.text = keybindsText;
    }

    // private void LateUpdate()
    // {
    //     if (target == null || KeysText == null) return;

    //     Vector3 targetPos = target.position + offset;
    //     targetPos.z = KeysText.transform.position.z;

    //     KeysText.transform.position = Vector3.SmoothDamp(
    //         KeysText.transform.position,
    //         targetPos,
    //         ref vel,
    //         damping
    //     );
    // }

    public static void restockKey()
    {
        keybindsText = "Press E to restock.";
    }

    public static void cleanKey()
    {
        keybindsText = "Press SPACE to clean.";
    }

    public static void clearKey()
    {
        keybindsText = "";
    }
}