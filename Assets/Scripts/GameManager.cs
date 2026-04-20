using UnityEngine;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TextMeshProUGUI turnText;

    public CustomDoubleLinkedList snapshotSystem = new();
    public Player player;

    [SerializeField] private Enemy[] enemies;

    private InputSystem_Actions input;

    private float timer = 0f;
    public float delay = 1f;
    private bool autoPlaying = false;

    private void Awake()
    {
        instance = this;
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Next.performed += ctx => NextTurn();
        input.Player.Previous.performed += ctx => PrevTurn();
        input.Player.SaveTurn.performed += ctx => SaveTurn();
        input.Player.AutoPlay.performed += ctx => StartAutoPlay();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        if (autoPlaying)
        {
            timer += Time.deltaTime;

            if (timer >= delay)
            {
                timer = 0f;

                if (snapshotSystem.pointer != null && snapshotSystem.pointer.Next != null)
                {
                    snapshotSystem.MoveForward();
                    LoadTurn();
                    UpdateTurnUI();
                }
                else
                {
                    autoPlaying = false;
                }
            }
        }
    }
    [Button("Guardar Turno")]
    public void SaveTurnButton()
    {
        SaveTurn();
    }

    [Button("Siguiente Turno")]
    public void NextTurnButton()
    {
        NextTurn();
    }

    [Button("Turno Anterior")]
    public void PrevTurnButton()
    {
        PrevTurn();
    }

    [Button("AutoPlay")]
    public void AutoPlayButton()
    {
        StartAutoPlay();
    }

    [Button("Ir al Último Turno")]
    public void GoToLastTurn()
    {
        snapshotSystem.GoToLast();
        LoadTurn();
        UpdateTurnUI();
    }

    [Button("Mostrar Historial (Recursivo)")]
    public void ShowHistoryRecursive()
    {
        snapshotSystem.RecursiveTraverse(snapshotSystem.head, node =>
        {
            Debug.Log("Turno: " + node.Value.Turn);
        });
    }

    [Button("Historial Inverso (Recursivo)")]
    public void ShowHistoryReverse()
    {
        snapshotSystem.RecursiveTraverseReverse(snapshotSystem.head, node =>
        {
            Debug.Log("Turno inverso: " + node.Value.Turn);
        });
    }
    public void StartAutoPlay()
    {
        autoPlaying = true;
        timer = 0f;
    }

    public void SaveTurn()
    {
        MoveEnemies();

        snapshotSystem.SaveTurn();
        UpdateTurnUI();
        Debug.Log("Guardado turno: " + snapshotSystem.Count);

    }

    void MoveEnemies()
    {
        foreach (Enemy enemy in enemies)
        {
            enemy.MoveTowardsPlayer(player.transform);
        }
    }

    public void LoadTurn()
    {
        snapshotSystem.LoadTurn(player);
    }

    public void NextTurn()
    {
        snapshotSystem.MoveForward();
        LoadTurn();
        UpdateTurnUI();
    }

    public void PrevTurn()
    {
        snapshotSystem.MoveBackwards();
        LoadTurn();
        UpdateTurnUI();
    }
    void UpdateTurnUI()
    {
        if (snapshotSystem.pointer != null)
        {
            turnText.text = "Turno: " + snapshotSystem.pointer.Value.Turn;
        }
    }
    public Enemy[] GetEnemies()
    {
        return enemies;
    }
}