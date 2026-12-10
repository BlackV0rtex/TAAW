using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyWorld : MonoBehaviour
{
    [Header("Параметры боя")]
    public EnemyType enemyType = EnemyType.Slime;
    [Range(1, 5)] public int difficulty = 1;
    public int enemyHP = 30;
    public int damageOnTimeout = 10;
    public bool useGenerator = false;

    [Header("Overworld-скрипты врага")]
    public MonoBehaviour[] overworldScripts;

    private Collider2D triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
    }

private void OnTriggerEnter2D(Collider2D other)
{
    // Добавь эту строку:
    Debug.Log($"1. Триггер врага сработал с объектом: {other.name}");
    
    if (BattleManager.Instance == null) return;
    if (BattleManager.Instance.InBattle) return;
    if (!other.CompareTag("Player")) return;

    BattleManager.Instance.StartBattle(gameObject, other.gameObject);
}
    public void EnterBattle()
    {
        if (triggerCollider != null) triggerCollider.enabled = false;
        foreach (var s in overworldScripts)
            if (s != null) s.enabled = false;
    }
    
}