using UnityEngine;
using System.Collections.Generic;

public class SnapshotNode
{
    public int Turn;

    public Vector3 playerPosition;
    public Vector3 playerRotation;

    public int str;
    public int dtx;
    public int spd;

    public List<Vector3> enemyPositions = new List<Vector3>();

    public SnapshotNode(Player player, int turn)
    {
        Turn = turn;

        playerPosition = player.transform.position;
        playerRotation = player.transform.eulerAngles;

        str = player.str;
        dtx = player.dtx;
        spd = player.spd;

        // Guardar posiciones de enemigos
        Enemy[] enemies = GameManager.instance.GetEnemies();

        foreach (Enemy enemy in enemies)
        {
            enemyPositions.Add(enemy.transform.position);
        }
    }
}