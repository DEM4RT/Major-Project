using System;
using UnityEngine;

// The action node allows a method to be executed as a part of a behaviour tree
public class ActionNode : Node
{
    // Store the action the node will execute
    private readonly Func<NodeState> action;
    
    // Contructor that recieves the action the node should perform
    public ActionNode(Func<NodeState> action)
    {
        // Assign the provided function as the action
        this.action = action;
    }

    // Runs the stored action and returns its result
    public override NodeState Tick()
    {
        return action();
    }
}
