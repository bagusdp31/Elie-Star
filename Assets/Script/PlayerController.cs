using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float minX = -8f;
    public float maxX = 8f;

    [Header("Sprites")]
    public Sprite normalSprite;
    public Sprite catchSprite;
    public Sprite eliesWandSprite;

    [Header("Catch Animation")]
    public float catchDuration = 0.2f;

    private SpriteRenderer spriteRenderer;
    private Sprite currentBaseSprite;
    private Coroutine catchCoroutine;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentBaseSprite = normalSprite;

        if (normalSprite != null)
        {
            spriteRenderer.sprite = normalSprite;
        }
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float input = Input.GetAxisRaw("Horizontal");

        transform.position += Vector3.right * input * moveSpeed * Time.deltaTime;

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);

        transform.position = new Vector3(
            clampedX,
            transform.position.y,
            transform.position.z
        );
    }

    public void PlayCatchSprite()
    {
        if (catchSprite == null) return;

        if (catchCoroutine != null)
        {
            StopCoroutine(catchCoroutine);
        }

        catchCoroutine = StartCoroutine(CatchSpriteRoutine());
    }

    IEnumerator CatchSpriteRoutine()
    {
        spriteRenderer.sprite = catchSprite;

        yield return new WaitForSeconds(catchDuration);

        spriteRenderer.sprite = currentBaseSprite;
    }

    public void ChangeToEliesWand()
    {
        if (eliesWandSprite == null) return;

        currentBaseSprite = eliesWandSprite;
        spriteRenderer.sprite = eliesWandSprite;
    }
}