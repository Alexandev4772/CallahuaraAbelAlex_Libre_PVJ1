using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    public int vidaMaximaEnemigo;
    public int velocidadEnemigo;
    public int dañoEnemigo;
    public int deteccionRangoEnemigo;
    public int deteccionAtaqueEnemigo;
    public int cadencia;
}
