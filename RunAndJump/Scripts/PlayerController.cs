using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;
    public float gravityModifier = 1.5f;
    public bool isOnGround = true;
    public bool gameOver = false;

    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;

    private AudioSource playerAudio;
    private Rigidbody playerRb;
    private Animator playerAnim;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();

        Physics.gravity *= gravityModifier;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            if (playerRb != null)
            {
                playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }

            isOnGround = false;

            if (playerAnim != null)
            {
                playerAnim.SetTrigger("Jump_trig");
            }

            if (dirtParticle != null)
            {
                dirtParticle.Stop();
            }

            if (playerAudio != null && jumpSound != null)
            {
                playerAudio.PlayOneShot(jumpSound, 1.0f);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;

            if (dirtParticle != null && !gameOver)
            {
                dirtParticle.Play();
            }
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            gameOver = true;
            Debug.Log("Game Over!");

            if (playerAnim != null)
            {
                playerAnim.SetBool("Death_b", true);
                playerAnim.SetInteger("DeathType_int", 1);
            }

            if (explosionParticle != null)
            {
                explosionParticle.Play();
            }

            if (dirtParticle != null)
            {
                dirtParticle.Stop();
            }

            if (playerAudio != null && crashSound != null)
            {
                playerAudio.PlayOneShot(crashSound, 1.0f);
            }
        }
    }
}
