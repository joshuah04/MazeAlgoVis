using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    // reference to other scripts
    [SerializeField] private MazeGenerator mazeGenerator;
    [SerializeField] private Pathfinder pathfinder;

    // inputs to modify and create maze
    [Header("Maze Generation")]
    [SerializeField] private TMP_Dropdown generationAlgorithmDropdown;
    [SerializeField] private Button generateMazeButton;
    [SerializeField] private TMP_InputField colsInput;
    [SerializeField] private TMP_InputField rowsInput;

    // inputs to modify and start path finding
    [Header("Pathfinding")]
    [SerializeField] private TMP_Dropdown pathfindingAlgorithmDropdown;
    [SerializeField] private Button startPathfindingButton;
    [SerializeField] private Button stopPathfindingButton;
    [SerializeField] private Button resetPathfindingButton;

    // text for stats
    [Header("Stats")]
    [SerializeField] private TextMeshProUGUI statsText;

    private void Start()
    {
        InitializeUI();
        // add event listners to the ui
        generateMazeButton.onClick.AddListener(OnGenerateMazeClick);
        startPathfindingButton.onClick.AddListener(OnStartPathfindingClick);
        stopPathfindingButton.onClick.AddListener(OnStopPathfindingClick);
        resetPathfindingButton.onClick.AddListener(OnResetPathfindingClick);
    }

    private void InitializeUI()
    {
        // add dropdown elements for maze and path finding algos
        generationAlgorithmDropdown.ClearOptions();
        List<string> generationOptions = new List<string>
        {
            "Kruskal's Algorithm",
            "Prim's Algorithm"
        };
        generationAlgorithmDropdown.AddOptions(generationOptions);

        pathfindingAlgorithmDropdown.ClearOptions();
        List<string> pathfindingOptions = new List<string>
        {
            "Breadth First Search",
            "Depth First Search",
            "Greedy Best First Search",
            "Dijkstra's Algorithm",
            "A*"
        };
        pathfindingAlgorithmDropdown.AddOptions(pathfindingOptions);

        // initial columns and rows for maze
        colsInput.text = "20";
        rowsInput.text = "20";
    }

    private void SetMazeDimensions(int cols, int rows)
    {
        mazeGenerator.SetCols(cols);
        mazeGenerator.SetRows(rows);
    }

    // methods to handle button click to generate maze
    private void OnGenerateMazeClick()
    {
        // get columns and rows of maze
        int cols = int.Parse(colsInput.text);
        int rows = int.Parse(rowsInput.text);

        // get maze generation algo
        if (generationAlgorithmDropdown.value == 0) mazeGenerator.SetAlgorithm(MazeGenerator.GenerationAlgorithm.Kruskals);
        else mazeGenerator.SetAlgorithm(MazeGenerator.GenerationAlgorithm.Prims);

        // set size of maze
        SetMazeDimensions(cols, rows);
        // generate maze
        mazeGenerator.GenerateMaze();
    }

    // method to handle button click to start path finding
    private void OnStartPathfindingClick()
    {
        // get path finding algo 
        Pathfinder.Algorithm algorithm = (Pathfinder.Algorithm)pathfindingAlgorithmDropdown.value;
        pathfinder.StartPathfinding(algorithm);
    }

    // method to handle button click to stop path finding
    private void OnStopPathfindingClick()
    {
        pathfinder.StopPathfinding();
    }

    // method to handle button click to stop path finding
    private void OnResetPathfindingClick()
    {
        pathfinder.StopPathfinding();
        pathfinder.ResetPathfinding();
    }
}