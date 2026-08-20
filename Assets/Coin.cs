using System.Collections;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject coinFlyEffectPrefab;
    public float respawnTime = 10f;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (!col.enabled) return; 

        if (coinFlyEffectPrefab != null)
        {
            GameObject fx = Instantiate(coinFlyEffectPrefab, transform.position, Quaternion.identity);
            fx.GetComponent<CoinEffect>().Play();
        }

        StartCoroutine(HideAndRespawn());
    }

    IEnumerator HideAndRespawn()
    {
        spriteRenderer.enabled = false;  
        col.enabled = false; 

        yield return new WaitForSeconds(respawnTime);

        spriteRenderer.enabled = true;   
        col.enabled = true;   
    }
}