using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform player;
    public float speed = 5f;
    AudioSource audio;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        audio = GetComponent<AudioSource>();

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("No object with tag 'Player' found.");
        }
    }

    void Update()
    {
        if (GameController.gameOver || player == null)
            return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            audio.Play();
            GameController.PlayerCaught();
            Debug.Log("Player lost!");
        }
    }
}
