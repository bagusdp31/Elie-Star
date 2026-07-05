using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public enum ObjectType
    {
        Item,
        Bomb
    }

    [Header("Object Type")]
    public ObjectType objectType;

    [Header("Falling")]
    public float fallSpeed = 4f;
    public float destroyY = -6f;

    [Header("Value")]
    public int scoreValue = 1;
    public int damageValue = 1;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver)
        {
            return;
        }

        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            player.PlayCatchSprite();
        }

        if (objectType == ObjectType.Item)
        {
            GameManager.instance.AddScore(scoreValue);
        }
        else if (objectType == ObjectType.Bomb)
        {
            GameManager.instance.ReduceLife(damageValue);
        }

        Destroy(gameObject);
    }
}