using System.Collections.Generic;
using UnityEngine;

// A sequance node executes its child nodes in order. They all must succeed to return a success
public class Sequence : Node
{
    // Store the child nodes belonging to the sequence
    private readonly List<Node> children;

    // Constructor that recieves a list of child nodes
    public Sequence(List<Node> children)
    {
        // Assign the provided child nodes to this sequence
        this.children = children;
    }

    // Executes each child node and checks for result
    public override NodeState Tick()
    {
        // Loop through each child in the list
        foreach (Node child in children)
        {
            // Execute the current child node and get its result
            NodeState result = child.Tick();

            // If a child fails or continues running, the remaing child nodes will not be executed
            if (result != NodeState.Success)
            {
                return result;
            }
        }

        // If every child returns success, the sequence returns success
        return NodeState.Success;
    }

}
