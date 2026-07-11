using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invoker
{
    Stack<ICommand> _commandList;
    public Invoker()
    {
        _commandList = new Stack<ICommand>();
    }
    public void AddCommand(ICommand command)
    {
        command.Excecute();
        _commandList.Push(command);
    }
    public void UndoCommand()
    {
        Debug.Log(_commandList.Count);
        if(_commandList.Count > 0)
        {
            ICommand lastestCommand = _commandList.Pop();
            lastestCommand.Undo();
        }
    }
}
