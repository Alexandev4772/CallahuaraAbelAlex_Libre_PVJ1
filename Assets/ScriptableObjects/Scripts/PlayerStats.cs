using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("Estadísticas")]
    public int vidaMaxima = 100;
    public float velocidad = 4f;
    public float jumpForce = 8f;
    public float cadencia = 0.2f;
    public float daño = 5f;

    [Header("Audio")]
    public AudioClip attackClip;
    public AudioClip jumpClip;
}