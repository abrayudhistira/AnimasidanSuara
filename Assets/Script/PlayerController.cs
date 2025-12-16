using UnityEngine;
using UnityEngine.Audio;

public class PlayerController : MonoBehaviour
{
    private Animator playerAnime;

    private AudioSource playerAudioSource;
    public AudioClip playerAudioClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAnime = GetComponent<Animator>();
        playerAnime.SetFloat("Speed_f", 1.0f);
        //playerAnime.SetTrigger("Jump_trig");
        //playerAnime.SetBool("Death_b", true);
        playerAudioSource = GetComponent<AudioSource>();
        playerAudioSource.PlayOneShot(playerAudioClip, 1.0f);
    }

    // Update is called once per frame
    void Update()
    {
        //playerAnime.SetTrigger("Jump_trig");
    }
}
