using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class Pathfinder : MonoBehaviour
{
    // enum of path finding algos
    public enum Algorithm
    {
        BreadthFirstSearch,
        DepthFirstSearch,
        GreedyBestFirst,
        Dijkstra,
        AStar
    }

    // reference maze generator
    [Header("References")]
    [SerializeField] private MazeGenerator mazeGenerator;

    // values to adjust visual settings
    [Header("Visuals")]
    [SerializeField] private float pathfindingSpeed = 0.1f;
    [SerializeField] private Color visitedColor = new Color(0.4f, 0.6f, 1.0f);
    [SerializeField] private Color pathColor = new Color(1.0f, 0.8f, 0.0f);
    [SerializeField] private Color frontierColor = new Color(1.0f, 0.6f, 0.2f);

    // ui to show stats
    [Header("Statistics")]
    [SerializeField] private TextMeshProUGUI statsText;

    // path finding states
    private bool isPathfinding = false;
    private Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
    private HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
    private Coroutine pathfindingCoroutine;

    // stat tracking
    private int cellsVisited = 0;
    private int pathLength = 0;
    private float timeTaken = 0f;

    public void StartPathfinding(Algorithm algorithm)
    {
        // stop current path finding 
        if (isPathfinding) StopPathfinding();

        // reset
        ResetPathfinding();
        isPathfinding = true;
        cellsVisited = 0;
        pathLength = 0;
        timeTaken = 0f;

        // get path finding algo
        switch (algorithm)
        {
            case Algorithm.BreadthFirstSearch:
                pathfindingCoroutine = StartCoroutine(BreadthFirstSearch());
                break;
            case Algorithm.DepthFirstSearch:
                pathfindingCoroutine = StartCoroutine(DepthFirstSearch());
                break;
            case Algorithm.GreedyBestFirst:
                pathfindingCoroutine = StartCoroutine(GreedyBestFirst());
                break;
            case Algorithm.Dijkstra:
                pathfindingCoroutine = StartCoroutine(Dijkstra());
                break;
            case Algorithm.AStar:
                pathfindingCoroutine = StartCoroutine(AStar());
                break;
        }
    }

    // stop path finding
    public void StopPathfinding()
    {
        if (pathfindingCoroutine != null)
        {
            StopCoroutine(pathfindingCoroutine);
            pathfindingCoroutine = null;
        }

        isPathfinding = false;
    }

    public void ResetPathfinding()
    {
        // clear data
        cameFrom.Clear();
        visited.Clear();
        for (int x = 0; x < mazeGenerator.Cols; x++)
        {
            for (int y = 0; y < mazeGenerator.Rows; y++)
            {
                // keep start and end colors and reset cell colors
                if ((x == mazeGenerator.startPoint.x && y == mazeGenerator.startPoint.y) ||
                    (x == mazeGenerator.endPoint.x && y == mazeGenerator.endPoint.y)) continue;

                if (mazeGenerator.grid[x, y]?.cellObject != null)
                {
                    Renderer renderer = mazeGenerator.grid[x, y].cellObject.GetComponent<Renderer>();
                    renderer.material.color = Color.grey;
                }
            }
        }
        // reset stats
        statsText.text = "Cells visited: 0\nPath length: 0\nTime: 0.00s";
    }

    // method to update color of cell
    private void VisualizeCell(Vector2Int position, Color color)
    {
        if (position != mazeGenerator.startPoint && position != mazeGenerator.endPoint)
        {
            Renderer renderer = mazeGenerator.grid[position.x, position.y].cellObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }
        }
    }

    // method to update stats
    private void UpdateStats()
    {
        statsText.text = $"Cells visited: {cellsVisited}\nPath length: {pathLength}\nTime: {timeTaken:F2}s";
    }

    // method for BFS path finding
    private IEnumerator BreadthFirstSearch()
    {
        float startTime = Time.time;

        // queue for frontier cells
        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        frontier.Enqueue(mazeGenerator.startPoint);
        visited.Add(mazeGenerator.startPoint);
        cellsVisited = 1;
        bool pathFound = false;

        while (frontier.Count > 0)
        {
            // get next cell from queue
            Vector2Int current = frontier.Dequeue();
            // update color of cell
            VisualizeCell(current, visitedColor);

            // update path color when end is reached
            if (current == mazeGenerator.endPoint)
            {
                List<Vector2Int> path = ReconstructPath(mazeGenerator.startPoint, mazeGenerator.endPoint);
                pathLength = path.Count;
                VisualizePath(path);
                pathFound = true;
                break;
            }

            // look at neighbors
            List<Vector2Int> neighbors = mazeGenerator.GetConnectedNeighbors(current);

            // if neighbor is unvisited then update frontier and record cell
            foreach (Vector2Int next in neighbors)
            {
                if (!visited.Contains(next))
                {
                    frontier.Enqueue(next);
                    visited.Add(next);
                    cellsVisited++;
                    cameFrom[next] = current;

                    VisualizeCell(next, frontierColor);
                }
            }
            timeTaken = Time.time - startTime;
            UpdateStats();
            yield return new WaitForSeconds(pathfindingSpeed);
        }
        // update stats
        UpdateStats();
        isPathfinding = false;
    }

    // method for DFS path finding
    private IEnumerator DepthFirstSearch()
    {
        float startTime = Time.time;

        // stack for frontier cells
        Stack<Vector2Int> frontier = new Stack<Vector2Int>();
        frontier.Push(mazeGenerator.startPoint);
        visited.Add(mazeGenerator.startPoint);
        cellsVisited = 1;

        bool pathFound = false;

        while (frontier.Count > 0)
        {
            // get next cell in stack
            Vector2Int current = frontier.Pop();
            // update color of cell
            VisualizeCell(current, visitedColor);

            // update path color when end is reached
            if (current == mazeGenerator.endPoint)
            {
                List<Vector2Int> path = ReconstructPath(mazeGenerator.startPoint, mazeGenerator.endPoint);
                pathLength = path.Count;
                VisualizePath(path);
                pathFound = true;
                break;
            }

            // check all neighbors
            List<Vector2Int> neighbors = mazeGenerator.GetConnectedNeighbors(current);
            // if neighbor is unvisited then update frontier and record cell
            foreach (Vector2Int next in neighbors)
            {
                if (!visited.Contains(next))
                {
                    frontier.Push(next);
                    visited.Add(next);
                    cellsVisited++;
                    cameFrom[next] = current;

                    VisualizeCell(next, frontierColor);
                }
            }

            // update stats
            timeTaken = Time.time - startTime;
            UpdateStats();
            yield return new WaitForSeconds(pathfindingSpeed);
        }
        UpdateStats();
        isPathfinding = false;
    }

    // method for GBF path finding
    private IEnumerator GreedyBestFirst()
    {
        float startTime = Time.time;

        // priority queue for frontier cells
        PriorityQueue<Vector2Int> frontier = new PriorityQueue<Vector2Int>();
        frontier.Enqueue(mazeGenerator.startPoint, Heuristic(mazeGenerator.startPoint, mazeGenerator.endPoint));
        visited.Add(mazeGenerator.startPoint);
        cellsVisited = 1;

        bool pathFound = false;

        while (!frontier.IsEmpty)
        {
            // get next cell in queue
            Vector2Int current = frontier.Dequeue();
            // update color of cell
            VisualizeCell(current, visitedColor);

            // update path color when end is reached
            if (current == mazeGenerator.endPoint)
            {
                List<Vector2Int> path = ReconstructPath(mazeGenerator.startPoint, mazeGenerator.endPoint);
                pathLength = path.Count;
                VisualizePath(path);
                pathFound = true;
                break;
            }

            // check all neighbors
            List<Vector2Int> neighbors = mazeGenerator.GetConnectedNeighbors(current);

            // if neighbor is unvisited then update frontier and record cell
            foreach (Vector2Int next in neighbors)
            {
                if (!visited.Contains(next))
                {
                    float priority = Heuristic(next, mazeGenerator.endPoint);

                    frontier.Enqueue(next, priority);
                    visited.Add(next);
                    cellsVisited++;
                    cameFrom[next] = current;

                    VisualizeCell(next, frontierColor);
                }
            }

            // update stats
            timeTaken = Time.time - startTime;
            UpdateStats();
            yield return new WaitForSeconds(pathfindingSpeed);
        }
        UpdateStats();
        isPathfinding = false;
    }

    // method for dijkstra path finding
    private IEnumerator Dijkstra()
    {
        float startTime = Time.time;
        // track distance from start to each cell
        Dictionary<Vector2Int, float> distance = new Dictionary<Vector2Int, float>();

        // initialize distances to "infinity"
        for (int x = 0; x < mazeGenerator.Cols; x++)
        {
            for (int y = 0; y < mazeGenerator.Rows; y++)
            {
                distance[new Vector2Int(x, y)] = float.MaxValue;
            }
        }
        // start distance is 0
        distance[mazeGenerator.startPoint] = 0;
        // priority queue with distance priority
        PriorityQueue<Vector2Int> queue = new PriorityQueue<Vector2Int>();
        queue.Enqueue(mazeGenerator.startPoint, 0);
        cellsVisited = 1;

        bool pathFound = false;

        while (!queue.IsEmpty)
        {
            // get cell with shortest distance
            Vector2Int current = queue.Dequeue();
            visited.Add(current);
            // update color of cell
            VisualizeCell(current, visitedColor);
            // update path color when end is reached
            if (current == mazeGenerator.endPoint)
            {
                List<Vector2Int> path = ReconstructPath(mazeGenerator.startPoint, mazeGenerator.endPoint);
                pathLength = path.Count;
                VisualizePath(path);
                pathFound = true;
                break;
            }
            // check all neighbors
            List<Vector2Int> neighbors = mazeGenerator.GetConnectedNeighbors(current);

            foreach (Vector2Int neighbor in neighbors)
            {
                // get distance to neighbor
                float tentative_distance = distance[current] + 1;

                // if there is a better path
                if (tentative_distance < distance[neighbor])
                {
                    // record path
                    distance[neighbor] = tentative_distance;
                    cameFrom[neighbor] = current;
                    //add to queue if not visited
                    if (!visited.Contains(neighbor))
                    {
                        queue.Enqueue(neighbor, distance[neighbor]);
                        cellsVisited++;
                        // update color of cell
                        VisualizeCell(neighbor, frontierColor);
                    }
                    else
                    {
                        // update priority
                        queue.ChangePriority(neighbor, distance[neighbor]);
                    }
                }
            }

            // update stats
            timeTaken = Time.time - startTime;
            UpdateStats();
            yield return new WaitForSeconds(pathfindingSpeed);
        }
        UpdateStats();
        isPathfinding = false;
    }

    // method for A* path finding
    private IEnumerator AStar()
    {
        float startTime = Time.time;
        // track cost from start to each cell
        Dictionary<Vector2Int, float> gScore = new Dictionary<Vector2Int, float>();
        gScore[mazeGenerator.startPoint] = 0;
        // track estimated total cost for each cell
        Dictionary<Vector2Int, float> fScore = new Dictionary<Vector2Int, float>();
        fScore[mazeGenerator.startPoint] = Heuristic(mazeGenerator.startPoint, mazeGenerator.endPoint);
        // priority queue with f as priority
        PriorityQueue<Vector2Int> openSet = new PriorityQueue<Vector2Int>();
        openSet.Enqueue(mazeGenerator.startPoint, fScore[mazeGenerator.startPoint]);
        // set for processed cells
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();
        bool pathFound = false;
        cellsVisited = 1;

        while (!openSet.IsEmpty)
        {
            // get cell with lowest f score
            Vector2Int current = openSet.Dequeue();
            closedSet.Add(current);
            // update color of cell
            VisualizeCell(current, visitedColor);

            // update path color when end is reached
            if (current == mazeGenerator.endPoint)
            {
                List<Vector2Int> path = ReconstructPath(mazeGenerator.startPoint, mazeGenerator.endPoint);
                pathLength = path.Count;
                VisualizePath(path);
                pathFound = true;
                break;
            }

            // check all neighbors
            List<Vector2Int> neighbors = mazeGenerator.GetConnectedNeighbors(current);

            foreach (Vector2Int neighbor in neighbors)
            {
                // skipped processed cells
                if (closedSet.Contains(neighbor))
                    continue;
                // get temp g score
                float tentative_gScore = gScore[current] + 1;

                // if neighbor isnt in the open set or there is a better path
                if (!gScore.ContainsKey(neighbor) || tentative_gScore < gScore[neighbor])
                {
                    // record better path
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentative_gScore;
                    fScore[neighbor] = gScore[neighbor] + Heuristic(neighbor, mazeGenerator.endPoint);

                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Enqueue(neighbor, fScore[neighbor]);
                        cellsVisited++;
                        // update color of cell
                        VisualizeCell(neighbor, frontierColor);
                    }
                    else
                    {
                        // update priority
                        openSet.ChangePriority(neighbor, fScore[neighbor]);
                    }
                }
            }

            // update stats
            timeTaken = Time.time - startTime;
            UpdateStats();
            yield return new WaitForSeconds(pathfindingSpeed);
        }
        UpdateStats();
        isPathfinding = false;
    }


    // method to calculate mahattan distance heuristic
    private float Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    // method to reconstruct path for end visual
    private List<Vector2Int> ReconstructPath(Vector2Int start, Vector2Int end)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = end;
        // go from end to start
        while (current != start)
        {
            path.Add(current);

            if (!cameFrom.ContainsKey(current))
            {
                return new List<Vector2Int>();
            }

            current = cameFrom[current];
        }

        // add start poitn and reverse to get path from start to end
        path.Add(start);
        path.Reverse();

        return path;
    }

    // method to visialize final path
    private void VisualizePath(List<Vector2Int> path)
    {
        foreach (Vector2Int pos in path)
        {
            VisualizeCell(pos, pathColor);
        }
    }
}