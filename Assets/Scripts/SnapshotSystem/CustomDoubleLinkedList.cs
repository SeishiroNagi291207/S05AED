using UnityEngine;

public class CustomDoubleLinkedList : DoubleLinkedList<SnapshotNode>
{
    public Node<SnapshotNode> pointer;

    public void SaveTurn()
    {
        if (pointer == null)
        {
            AddSnapshot();
            return;
        }

        if (pointer != tail)
        {
            RemoveFromPosition(pointer);
        }

        AddSnapshot();
    }

    void AddSnapshot()
    {
        SnapshotNode snapshot = new SnapshotNode(GameManager.instance.player, Count);
        base.Add(snapshot);
        pointer = tail;
    }

    public void MoveBackwards()
    {
        if (pointer == null || pointer.Prev == null) return;
        pointer = pointer.Prev;
    }

    public void MoveForward()
    {
        if (pointer == null || pointer.Next == null) return;
        pointer = pointer.Next;
    }

    public void LoadTurn(Player player)
    {
        if (pointer == null) return;

        var data = pointer.Value;

        Debug.Log("Turno: " + data.Turn);

        // Restaurar jugador
        player.transform.position = data.playerPosition;
        player.transform.eulerAngles = data.playerRotation;

        player.str = data.str;
        player.dtx = data.dtx;
        player.spd = data.spd;

        // Restaurar enemigos
        Enemy[] enemies = GameManager.instance.GetEnemies();

        for (int i = 0; i < enemies.Length; i++)
        {
            if (i < data.enemyPositions.Count)
            {
                enemies[i].transform.position = data.enemyPositions[i];
            }
        }
    }
    public void GoToLast()
    {
        pointer = tail;
    }
}