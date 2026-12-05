
using System;
using UnityEngine;

public class PlayerSteps : MonoBehaviour
{
    public event Action FootstepPlayed;

    public AudioClip[] sounds;
    public float stepDistance = 1f;
    public float volume = 1f;

    private PlayerMovement _player;
    private Rigidbody2D _rigidBody;
    private AudioSource _audioSource;

    private float _distance;
    private int _lastClip = -1;

    private void Awake()
    {
        _player = GetComponent<PlayerMovement>();
        _rigidBody = GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();

        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
    }

    private void LateUpdate()
    {
        if (_player == null || _rigidBody == null || _player.direction == Vector2.zero)
        {
            _distance = 0;
            return;
        }

        _distance += _rigidBody.linearVelocity.magnitude * Time.deltaTime;

        if (_distance < Mathf.Max(0.1f, stepDistance))
        {
            return;
        }

        _distance %= Mathf.Max(0.1f, stepDistance);

        if (sounds == null || sounds.Length == 0)
        {
            return;
        }

        // Select a random sound without repeating the previous one.
        int first = UnityEngine.Random.Range(0, sounds.Length);
        int selected = -1;

        for (int i = 0; i < sounds.Length; i++)
        {
            int index = (first + i) % sounds.Length;

            if (sounds[index] == null)
                continue;

            selected = index;

            if (index != _lastClip)
                break;
        }

        if (selected < 0)
        {
            return;
        }

        _audioSource.PlayOneShot(sounds[selected], volume);

        _lastClip = selected;
        FootstepPlayed?.Invoke();
    }

    private void OnDisable()
    {
        _distance = 0;
    }
}
