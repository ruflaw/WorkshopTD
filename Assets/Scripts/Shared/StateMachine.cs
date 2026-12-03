using UnityEngine;
using System;
using System.Collections.Generic;

public interface IState<TContext>
{
    public void Enter(TContext context);
    public void Update(TContext context);
    public void Exit(TContext context);
}

public class StateMachine<TContext>
{
    private readonly TContext _context;
    private readonly Dictionary<Type, IState<TContext>> _states = new();
    
    public IState<TContext> CurrentState { get; private set; }

    public StateMachine(TContext context)
    {
        _context = context;
    }

    public void AddState(IState<TContext> state)
    {
        _states[state.GetType()] = state;
    }

     public TState GetState<TState>() where TState : class, IState<TContext>
    {
        if (_states.TryGetValue(typeof(TState), out IState<TContext> state))
        {
            return state as TState;
        }

        throw new Exception($"The state {typeof(TState).Name} wasn't registered in the StateMachine.");
    }

    public void ChangeState<TState>(bool callEnterExitIfSameState = false) where TState : IState<TContext>
    {
        Type newStateType = typeof(TState);
        
        if (!_states.TryGetValue(newStateType, out IState<TContext> newState))
        {
            throw new Exception($"The state {newStateType.Name} wasn't registered in the StateMachine.");
        }

        if (!callEnterExitIfSameState && CurrentState == newState)
            return;

        CurrentState?.Exit(_context);
        CurrentState = newState;
        CurrentState.Enter(_context);
    }

    public void Update() => CurrentState?.Update(_context);
}
