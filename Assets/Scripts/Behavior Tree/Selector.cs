using System.Collections.Generic;
using UnityEngine;

// A sequance node executes its child nodes in order. It succeeds as soon as one child is a success
public class Selector : Node
{
    // Stores the child nodes belonging to this selector
    private readonly List<Node> children;

    // Constructor that receives a list of child nodes
    public Selector(List<Node> children)
    {
        // Assign the provided child nodes to this selector
        this.children = children;
    }

    //Executes each child node and checks its result
    public override NodeState Tick()
    {
        // Loop through each child node in the list
        foreach (Node child in children)
        {
            // Execute the currnent child node and get the result 
            NodeState result = child.Tick();

            // If the child retuns a success or running, return the result. The remaining nodes will not be executed
            if (result != NodeState.Failure)
            {
                return result;
            }
        }

        // If every child returns failure, the selector returns failure
        return NodeState.Failure;
    }
}
