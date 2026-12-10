using System.Collections;
using UnityEngine;

public class BattleVisualEffects : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("Спрайты")]
    public Sprite normalSprite;
    public Sprite attackSprite;
    public Sprite hitSprite;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (normalSprite == null && spriteRenderer != null)
            normalSprite = spriteRenderer.sprite;
    }

    public IEnumerator PlayHit(float duration = 0.5f)
    {
        if (spriteRenderer == null) yield break;
        Vector3 startPos = transform.position; 
        if (hitSprite != null) spriteRenderer.sprite = hitSprite;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float xOffset = Random.Range(-0.2f, 0.2f);
            transform.position = startPos + new Vector3(xOffset, 0, 0);
            spriteRenderer.color = Color.Lerp(Color.white, Color.red, Mathf.PingPong(elapsed * 15f, 0.5f));
            yield return null;
        }

        transform.position = startPos;
        spriteRenderer.color = Color.white;
        if (normalSprite != null) spriteRenderer.sprite = normalSprite;
    }

    public IEnumerator PlayAttack(float duration = 0.3f)
    {
        if (spriteRenderer == null) yield break;
        if (attackSprite != null) spriteRenderer.sprite = attackSprite;
        yield return new WaitForSeconds(duration);
        if (normalSprite != null) spriteRenderer.sprite = normalSprite;
    }
}