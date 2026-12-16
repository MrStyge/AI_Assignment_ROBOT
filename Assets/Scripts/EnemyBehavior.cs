using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;

    private float AggroDistance = 3f;
    private float ChaseDistance = 10f;

    private float chaseRepeathTimer; 

    public enum EnemyStates
    {
        Patrolling,
        Chasing,
        Attacking
    }

    public EnemyStates currentState = EnemyStates.Patrolling;

    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();

    }

    private void Start()
    {
        controller.InitializeController();

        //List<Vector2Int> path = GetPath(new Vector3(14, 0, -14));
 //       List<Vector2Int> path = GetDijkstrasPath(GameManager.Instance.player.transform.position);




      Patrol(); 



    //    if (path.Count > 0) {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
     //       controller.SetMoveBuffer(path);
     //   }
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        //MoveNorth();

        CheckAggro();




        switch (currentState) {
            case EnemyStates.Patrolling:
                Patrol();
                break;

            case EnemyStates.Chasing:
                Chase();
                break;

            case EnemyStates.Attacking:
                Attack();
                break;
        }
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)

        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);


        // you can check if a point is even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal)) {
            return path;
        }





        // you can get the 8 neighbors of a tile
        List<Vector2Int> neighbors = controller.GetNeighbors(start);

        // This current acts as a marker for where i currently am in the algorithm
        Vector2Int current = start;

        for (int i = 0; i < neighbors.Count; i++) {
            // can step will see if you can actually walk to this tile FROM x to y
            // if the tile you want to walk to is too far away it won't work
            // CanStep will also do a IsWalkable check for you.
            if (controller.CanStep(current, neighbors[i])) {
                current = neighbors[i];
                path.Add(current);
            }
        }

        // The following code is just filling the path with more tiles going positive in x.
        // if at any point i reach a tile that i can't step on, i break the for loop.
        for (int i = 0; i < 100; i++) {
            if (controller.CanStep(current, current + new Vector2Int(1, 0))) {
                current = current + new Vector2Int(1, 0);
                path.Add(current);
            } else {
                break;
            }
        }

        // You can also try to shoot at a position! like the player >:)
        // Adding multiple at the same time means that the enemy will
        // stop moving and shoot until it's shoot buffer is empty

        // Remember! The shoot buffer is not part of the grid positions,
        // It only lives in world position.
        controller.AddShootBuffer(transform.position + new Vector3(10, 0, 0));
        controller.AddShootBuffer(transform.position + new Vector3(-10, 0, 0));
        controller.AddShootBuffer(transform.position + new Vector3(0, 0, 10));
        controller.AddShootBuffer(transform.position + new Vector3(0, 0, -10));

        return path;
    }



    public List<Vector2Int> GetBFSPath(Vector3 g)
    {
        Debug.Log("Using BFS");
        List<Vector2Int> path = new List<Vector2Int>(); // the path to follow 
        Vector2Int goal = controller.GetPosition(g);
        Vector2Int start = controller.GetPosition(transform.position); // the current node 
        Queue<Vector2Int> searchQue = new Queue<Vector2Int>(); // what we are searching for 
        var visited = new HashSet<Vector2Int>(); // what we have visisted 
        var lastVisited = new Dictionary<Vector2Int, Vector2Int>(); // what we have last visited 
        Vector2Int current = start;

        searchQue.Enqueue(start);
        visited.Add(start);

        while (searchQue.Count > 0) {
            current = searchQue.Dequeue();
            if (current == goal) {
                return BuildPath(lastVisited, start, goal);
            }

            foreach (Vector2Int neighbor in controller.GetNeighbors(current)) { // for every neighbor with where we are standing 
             if (!controller.CanStep(current, neighbor)) continue;
                if (!visited.Contains(neighbor)) { // if we haven't visisted it
                    visited.Add(neighbor); // add it to visited 
                    lastVisited[neighbor] = current; // say where we came from
                    searchQue.Enqueue(neighbor); // set in to search que 
                }
            }
        }
        return path;
    }


    public List<Vector2Int> GetDijkstrasPath(Vector3 g)
    {
        Debug.Log("Using DI");
        List<Vector2Int> path = new List<Vector2Int>(); // A list for path 
        Vector2Int goal = controller.GetPosition(g); // Goal position (players position)
        Vector2Int start = controller.GetPosition(transform.position); // Start position (enemies own position)
        List<Vector2Int> priorityQueue = new List<Vector2Int>(); // Using a list for the priorityque(list) 

        Vector2Int current = start; // set current as start to keep it seperate 




        var lastVisited = new Dictionary<Vector2Int, Vector2Int>(); // A dictionary to keep track of lastvivisted 
        var distances = new Dictionary<Vector2Int, float>(); // a dictionary for all of the different distances to keep track of
        foreach (Vector2Int pos in controller.map.Keys) {
            distances[pos] = Mathf.Infinity;
        }
        distances[start] = 0; // set the first one as 0 

        priorityQueue.Add(start);


        while (priorityQueue.Count > 0) {
           
            int index = 0; 
            float lowestDis = distances[priorityQueue[0]]; 

            for(int i = 1; i < priorityQueue.Count; i++)
            {
                Vector2Int thisNode = priorityQueue[i]; 
                if(distances[thisNode] < lowestDis)
                {
                    lowestDis = distances[thisNode]; 
                    index = i; 
                }

            }
            current = priorityQueue[index];
            priorityQueue.RemoveAt(index);

            if (current == goal) {
                return BuildPath(lastVisited, start, goal);
            }

            foreach (Vector2Int neighbor in controller.GetNeighbors(current)) { // for every neighbor 
                 if (!controller.CanStep(current, neighbor)) continue;
                float weight = Vector2Int.Distance(current, neighbor);
                float newDistance = distances[current] + weight;

                if (distances[neighbor] > newDistance) {
                    distances[neighbor] = newDistance;
                    lastVisited[neighbor] = current;

                    if (!priorityQueue.Contains(neighbor)) {
                        priorityQueue.Add(neighbor);
                    }
                }

            }
        }


        return path;
    }


    public List<Vector2Int> GetAStar(Vector3 g)
    {
        Debug.Log("Using AStar");
        List<Vector2Int> path = new List<Vector2Int>(); // A list for path 
        Vector2Int goal = controller.GetPosition(g); // Goal position (players position)
        Vector2Int start = controller.GetPosition(transform.position); // Start position (enemies own position)
        List<Vector2Int> priorityQueue = new List<Vector2Int>(); // Using a list for the priorityque(list) 
        Vector2Int current = start; // set current as start to keep it seperate 




        var lastVisited = new Dictionary<Vector2Int, Vector2Int>(); // A dictionary to keep track of lastvivisted 
        var distances = new Dictionary<Vector2Int, float>(); // a dictionary for all of the different distances to keep track of

        foreach (Vector2Int pos in controller.map.Keys) {
            distances[pos] = Mathf.Infinity;
        }
        distances[start] = 0; // set the first one as 0 

        priorityQueue.Add(start);


        while (priorityQueue.Count > 0) {

            int index = 0; 
            float lowestFValue = distances[priorityQueue[0]] + Heuristic(priorityQueue[0], goal);

            for(int i = 1; i < priorityQueue.Count; i++)
            {
                Vector2Int thisNode = priorityQueue[i]; 
                float fScore = distances[thisNode] + Heuristic(thisNode, goal); 

                if(fScore < lowestFValue)
                {
                    lowestFValue = fScore; 
                    index = i; 
                }
            }

            current = priorityQueue[index];
            priorityQueue.RemoveAt(index);

            if (current == goal) {
                return BuildPath(lastVisited, start, goal);
            }

            foreach (Vector2Int neighbor in controller.GetNeighbors(current)) { // for every neighbor 
                if (!controller.CanStep(current, neighbor)) continue;
                float weight = Vector2Int.Distance(current, neighbor);
                float newDistance = distances[current] + weight;

                if (distances[neighbor] > newDistance) {
                    distances[neighbor] = newDistance;
                    lastVisited[neighbor] = current;

                    if (!priorityQueue.Contains(neighbor)) {
                        priorityQueue.Add(neighbor);
                    }
                }

            }
        }
        return path;
    }





    private List<Vector2Int> BuildPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int goal)
    {
        var pathList = new List<Vector2Int>();
        Vector2Int current = goal;

        while (current != start) {
            pathList.Add(current);
            current = cameFrom[current];

        }
        pathList.Reverse();
        return new List<Vector2Int>(pathList);
    }

    private float Heuristic(Vector2Int current, Vector2Int goal)
    {
        //return Vector2Int.Distance(current, goal);

        int dx = Mathf.Abs(current.x - goal.x);
        int dy = Mathf.Abs(current.y - goal.y);
        return (dx + dy) + (Mathf.Sqrt(2f) - 2f) * Mathf.Min(dx, dy);
    }


    public void Patrol()
    {
        if (controller.moveBuffer.Count == 0) {
            Vector3 targetPos = RandomPos();
            if(controller.IsWalkable(controller.GetPosition(targetPos)))
            {
            controller.SetMoveBuffer(GetAStar(targetPos));    
            }
            

        }


    }


    public void Chase()
    {
       
        if (controller.moveBuffer.Count == 0)   {

            List<Vector2Int> path = GetAStar(GameManager.Instance.player.transform.position);    

           if(path.Count > 0)
            {
            controller.SetMoveBuffer(path); 
            }
          

        }
    }


    public void Attack()
    {
        if (controller.moveBuffer.Count > 0) {
            controller.moveBuffer.Clear();
        }
        if (controller.shootBuffer.Count == 0) {
            controller.AddShootBuffer(GameManager.Instance.player.transform.position);
        }

    }


    public Vector3 RandomPos()
    {
        int rnd = Random.Range(0, controller.map.Count);
        Vector2Int gridPos = controller.map.Keys.ElementAt(rnd);
        return controller.map[gridPos].tile.tile_object.transform.position;
    }

    private void CheckAggro()
    {
        float distance = Vector3.Distance(transform.position, GameManager.Instance.player.transform.position);
        if (distance < AggroDistance) {
            if (currentState != EnemyStates.Attacking) {
                Debug.Log("Attacking player!");
                 controller.moveBuffer.Clear();
                currentState = EnemyStates.Attacking;
            }
        } else if (distance < ChaseDistance) {
            if (currentState != EnemyStates.Chasing) {
                Debug.Log("Chasing the player!");
                if(controller.moveBuffer.Count > 1)
                {
                    controller.moveBuffer.RemoveRange(1, controller.moveBuffer.Count - 1); 
                }
                currentState = EnemyStates.Chasing;
            }
        }

           


          else {
            currentState = EnemyStates.Patrolling;
        }
    }
}
