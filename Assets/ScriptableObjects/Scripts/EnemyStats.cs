using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Estadísticas")]
    public int vidaMaximaEnemigo;
    public int velocidadEnemigo;
    public int dañoEnemigo;
    public int deteccionRangoEnemigo;
    public int deteccionAtaqueEnemigo;
    public int cadencia;

    [Header("Audio")]
    public AudioClip attackClip;
}
