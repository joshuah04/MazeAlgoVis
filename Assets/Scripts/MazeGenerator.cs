using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MazeGenerator : MonoBehaviour
{
    // different maze gen algos
    public enum GenerationAlgorithm
    {
        Kruskals,
        Prims
    }

    // set size of maze
    [SerializeField] private int cols = 20;
    [SerializeField] private int rows = 20;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject cellPrefab;
    // default to kruskals algo
    [SerializeField] private GenerationAlgorithm algorithm = GenerationAlgorithm.Kruskals;

    public Cell[,] grid;
    private List<GameObject> wallObjects = new List<GameObject>();
    private List<Wall> walls = new List<Wall>();

    // public references for grid
    public int Cols => cols;
    public int Rows => rows;

    public Vector2Int startPoint = new Vector2Int(0, 0);
    public Vector2Int endPoint;

    // methods to set size of maze from ui
    public void SetCols(int newCols)
    {
        cols = newCols;
    }

    public void SetRows(int newRows)
    {
        rows = newRows;
    }

    // method to set algo from ui
    public void SetAlgorithm(GenerationAlgorithm newAlgorithm)
    {
        algorithm = newAlgorithm;
    }

    private void Start()
    {
        // target cell is top right of maze
        endPoint = new Vector2Int(cols - 1, rows - 1);
        GenerateMaze();
    }

    public void GenerateMaze()
    {
        // reset maze
        ClearMaze();
        // create new end point in case if size changes
        endPoint = new Vector2Int(cols - 1, rows - 1);
        // create grid of cells
        grid = new Cell[cols, rows];
        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                // create cell at location
                grid[x, y] = new Cell(x, y);
                // create a cell game obj
                GameObject cellObj = Instantiate(cellPrefab, new Vector3((x + 0.5f) * cellSize, 0, (y + 0.5f) * cellSize), Quaternion.identity);
                cellObj.transform.localScale = new Vector3(cellSize * 0.9f, 0.1f, cellSize * 0.9f);
                cellObj.transform.parent = transform;
                cellObj.name = $"Cell_{x}_{y}";
                grid[x, y].cellObject = cellObj;
            }
        }

        // create internal walls
        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                // add vertical wall to the right if not at the rightmost edge
                if (x < cols - 1)
                {
                    Wall wall = new Wall(grid[x, y], grid[x + 1, y], WallOrientation.Vertical);
                    walls.Add(wall);
                }

                // add horizontal wall below if not at the bottom edge
                if (y < rows - 1)
                {
                    Wall wall = new Wall(grid[x, y], grid[x, y + 1], WallOrientation.Horizontal);
                    walls.Add(wall);
                }
            }
        }

        // choose algorithm
        if (algorithm == GenerationAlgorithm.Kruskals) KruskalsMazeGeneration();
        else PrimsMazeGeneration();

        InstantiateWalls();

        // start cell is green, end cell is red
        grid[startPoint.x, startPoint.y].cellObject.GetComponent<Renderer>().material.color = Color.green;
        grid[endPoint.x, endPoint.y].cellObject.GetComponent<Renderer>().material.color = Color.red;
    }

    private void KruskalsMazeGeneration()
    {
        // use a disjoint set to track connections
        DisjointSet disjointSet = new DisjointSet(cols * rows);

        // randomize the order of walls
        walls = walls.OrderBy(w => Random.value).ToList();


        foreach (Wall wall in walls.ToList())
        {
            // convert cell coords to index
            int cell1Id = wall.cell1.x + wall.cell1.y * cols;
            int cell2Id = wall.cell2.x + wall.cell2.y * cols;

            // if cells arent connected
            if (disjointSet.Find(cell1Id) != disjointSet.Find(cell2Id))
            {
                // connect the cells
                disjointSet.Union(cell1Id, cell2Id);
                // remove wall to create passage
                walls.Remove(wall);
            }
        }
    }

    private void PrimsMazeGeneration()
    {
        // track visited cells
        bool[,] visited = new bool[cols, rows];
        List<Wall> wallList = new List<Wall>();

        // start from random cell
        int startX = Random.Range(0, cols);
        int startY = Random.Range(0, rows);
        visited[startX, startY] = true;

        // add all walls conected to the starting cell
        foreach (Wall wall in walls.Where(w =>
            (w.cell1.x == startX && w.cell1.y == startY) ||
            (w.cell2.x == startX && w.cell2.y == startY)))
        {
            wallList.Add(wall);
        }

        // process walls until none left
        while (wallList.Count > 0)
        {
            // get random wall
            int randomIndex = Random.Range(0, wallList.Count);
            Wall currentWall = wallList[randomIndex];
            wallList.RemoveAt(randomIndex);

            Cell cell1 = currentWall.cell1;
            Cell cell2 = currentWall.cell2;

            // if wall divides visted cell from unvisited cell
            if (visited[cell1.x, cell1.y] != visited[cell2.x, cell2.y])
            {
                // create passage
                walls.Remove(currentWall);

                // mark unvisited cell
                Cell unvisitedCell = visited[cell1.x, cell1.y] ? cell2 : cell1;
                visited[unvisitedCell.x, unvisitedCell.y] = true;

                // add walls connected to new visited cell
                foreach (Wall wall in walls.Where(w =>
                    (w.cell1.x == unvisitedCell.x && w.cell1.y == unvisitedCell.y) ||
                    (w.cell2.x == unvisitedCell.x && w.cell2.y == unvisitedCell.y)))
                {
                    if (!wallList.Contains(wall))
                    {
                        wallList.Add(wall);
                    }
                }
            }
        }
    }

    // create wall objects
    private void InstantiateWalls()
    {
        // internal walls
        foreach (Wall wall in walls)
        {
            Vector3 position;
            Quaternion rotation;
            // create hori or vert walls
            if (wall.orientation == WallOrientation.Horizontal)
            {
                position = new Vector3((wall.cell1.x + 0.5f) * cellSize, 0.5f, (wall.cell1.y + 1) * cellSize);
                rotation = Quaternion.Euler(0, 0, 0);
            }
            else
            {
                position = new Vector3((wall.cell1.x + 1) * cellSize, 0.5f, (wall.cell1.y + 0.5f) * cellSize);
                rotation = Quaternion.Euler(0, 90, 0);
            }

            // create wall object
            GameObject wallObj = Instantiate(wallPrefab, position, rotation);
            wallObj.transform.localScale = new Vector3(cellSize, 1f, 0.1f);
            wallObj.transform.parent = transform;
            wallObjects.Add(wallObj);
        }

        // outer walls
        GameObject topWall = Instantiate(wallPrefab, new Vector3(cols * cellSize / 2, 0.5f, 0), Quaternion.identity);
        topWall.transform.localScale = new Vector3(cols * cellSize, 1f, 0.1f);
        topWall.transform.parent = transform;
        wallObjects.Add(topWall);

        GameObject bottomWall = Instantiate(wallPrefab, new Vector3(cols * cellSize / 2, 0.5f, rows * cellSize), Quaternion.identity);
        bottomWall.transform.localScale = new Vector3(cols * cellSize, 1f, 0.1f);
        bottomWall.transform.parent = transform;
        wallObjects.Add(bottomWall);

        GameObject leftWall = Instantiate(wallPrefab, new Vector3(0, 0.5f, rows * cellSize / 2), Quaternion.Euler(0, 90, 0));
        leftWall.transform.localScale = new Vector3(rows * cellSize, 1f, 0.1f);
        leftWall.transform.parent = transform;
        wallObjects.Add(leftWall);

        GameObject rightWall = Instantiate(wallPrefab, new Vector3(cols * cellSize, 0.5f, rows * cellSize / 2), Quaternion.Euler(0, 90, 0));
        rightWall.transform.localScale = new Vector3(rows * cellSize, 1f, 0.1f);
        rightWall.transform.parent = transform;
        wallObjects.Add(rightWall);
    }

    // remove current maze
    private void ClearMaze()
    {
        foreach (GameObject wall in wallObjects)
        {
            // delete all walls
            Destroy(wall);
        }

        // empty lists
        wallObjects.Clear();
        walls.Clear();

        // delete cells in grid
        if (grid != null)
        {
            for (int x = 0; x < grid.GetLength(0); x++)
            {
                for (int y = 0; y < grid.GetLength(1); y++)
                {
                    if (grid[x, y] != null && grid[x, y].cellObject != null)
                    {
                        Destroy(grid[x, y].cellObject);
                    }
                }
            }
        }
    }

    // get all neighbors from a cell
    public List<Vector2Int> GetConnectedNeighbors(Vector2Int position)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        int x = position.x;
        int y = position.y;

        // check right, left, top, and bottom cell/neighbor
        if (x < cols - 1 && !walls.Any(w =>
            (w.cell1.x == x && w.cell1.y == y && w.cell2.x == x + 1 && w.cell2.y == y) ||
            (w.cell2.x == x && w.cell2.y == y && w.cell1.x == x + 1 && w.cell1.y == y)))
        {
            neighbors.Add(new Vector2Int(x + 1, y));
        }

        if (x > 0 && !walls.Any(w =>
            (w.cell1.x == x - 1 && w.cell1.y == y && w.cell2.x == x && w.cell2.y == y) ||
            (w.cell2.x == x - 1 && w.cell2.y == y && w.cell1.x == x && w.cell1.y == y)))
        {
            neighbors.Add(new Vector2Int(x - 1, y));
        }

        if (y > 0 && !walls.Any(w =>
            (w.cell1.x == x && w.cell1.y == y - 1 && w.cell2.x == x && w.cell2.y == y) ||
            (w.cell2.x == x && w.cell2.y == y - 1 && w.cell1.x == x && w.cell1.y == y)))
        {
            neighbors.Add(new Vector2Int(x, y - 1));
        }

        if (y < rows - 1 && !walls.Any(w =>
            (w.cell1.x == x && w.cell1.y == y && w.cell2.x == x && w.cell2.y == y + 1) ||
            (w.cell2.x == x && w.cell2.y == y && w.cell1.x == x && w.cell1.y == y + 1)))
        {
            neighbors.Add(new Vector2Int(x, y + 1));
        }

        return neighbors;
    }
}

