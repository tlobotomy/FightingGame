using UnityEngine;

public class PlaySoundOnEnter : StateMachineBehaviour {
    public AudioClip soundClip;
    [Range(0f, 1f)]
    public float volume = 1f;

    // Called automatically when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        AudioSource audioSource = animator.GetComponent<AudioSource>();

        if (audioSource != null && soundClip != null) {
            audioSource.PlayOneShot(soundClip, volume);
        }
    }
}
