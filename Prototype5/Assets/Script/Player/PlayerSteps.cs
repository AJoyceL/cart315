using System;
using UnityEngine;

public class PlayerSteps : MonoBehaviour
{
    // Event triggered whenever a footstep sound is played.
    public event Action FootstepPlayed;

    // Array containing the available footstep sound clips.
    public AudioClip[] sounds;

    // Distance the player must travel before another footstep plays.
    public float stepDistance = 1f;

    // Controls the volume of the footstep sounds.
    public float volume = 1f;

    // References to the player's movement, physics, and audio components.
    private PlayerMovement _player;
    private Rigidbody2D _rigidBody;
    private AudioSource _audioSource;

    // Tracks the distance travelled since the last footstep.
    private float _distance;

    // Stores the index of the last sound played to avoid repetition.
    private int _lastClip = -1;

    private void Awake()
    {
        // Get the required components attached to the player.
        _player = GetComponent<PlayerMovement>();
        _rigidBody = GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();

        // Prevent the audio from playing automatically or looping.
        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
    }

    private void LateUpdate()
    {
        // Check whether the required components exist and the player is moving.
        // Reset the distance if the player is standing still.
        if (_player == null || _rigidBody == null || _player.direction == Vector2.zero)
        {
            _distance = 0;
            return;
        }

        // Add the distance travelled by the player during this frame.
        _distance += _rigidBody.linearVelocity.magnitude * Time.deltaTime;

        // Wait until the player has travelled the required distance.
        if (_distance < Mathf.Max(0.1f, stepDistance))
        {
            return;
        }

        // Keep any remaining distance for the next footstep.
        _distance %= Mathf.Max(0.1f, stepDistance);

        // Check whether any footstep sounds have been assigned.
        if (sounds == null || sounds.Length == 0)
        {
            return;
        }

        // Select a random sound without repeating the previous one.
        int first = UnityEngine.Random.Range(0, sounds.Length);
        int selected = -1;

        // Search through the sound array for a valid audio clip.
        for (int i = 0; i < sounds.Length; i++)
        {
            int index = (first + i) % sounds.Length;

            // Skip empty slots in the sound array.
            if (sounds[index] == null)
                continue;

            selected = index;

            // Stop searching if the selected sound is different from the last one.
            if (index != _lastClip)
                break;
        }

        // Stop if no valid sound was found.
        if (selected < 0)
        {
            return;
        }

        // Play the selected footstep sound at the specified volume.
        _audioSource.PlayOneShot(sounds[selected], volume);

        // Remember the selected sound for the next footstep.
        _lastClip = selected;

        // Trigger the footstep event.
        FootstepPlayed?.Invoke();
    }

    private void OnDisable()
    {
        // Reset the travelled distance when the script is disabled.
        _distance = 0;
    }
}