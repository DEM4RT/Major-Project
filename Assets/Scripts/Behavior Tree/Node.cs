using UnityEngine;

// Defines the possible states a BT node can return
public enum NodeState
{
    // The node is still being executed and not finnished
    Running,
    // The node has finished successfully
    Success,
    // The node failed to complete its task
    Failure
}

public abstract class Node
{
    // Used to execute the node and return its current state
    public abstract NodeState Tick();
}
