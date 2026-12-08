using System;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    public static ActionManager instance { get; private set; }

    public event Action<GameObject, AudioClip> OnPlayerAttack;
    public event Action<GameObject, AudioClip> OnPlayerJump;
    public event Action<GameObject, AudioClip> OnEnemyAttack;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RaisePlayerAttack(GameObject actor, AudioClip clip)
    {
        OnPlayerAttack?.Invoke(actor, clip);
    }

    public void RaisePlayerJump(GameObject actor, AudioClip clip)
    {
        OnPlayerJump?.Invoke(actor, clip);
    }

    public void RaiseEnemyAttack(GameObject enemy, AudioClip clip)
    {
        OnEnemyAttack?.Invoke(enemy, clip);
    }
}
