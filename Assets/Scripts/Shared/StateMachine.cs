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

    public void ChangeState<TState>() where TState : IState<TContext>
    {
        Type newStateType = typeof(TState);
        
        if (!_states.TryGetValue(newStateType, out IState<TContext> newState))
        {
            throw new Exception($"L'état {newStateType.Name} n'a pas été enregistré dans la StateMachine.");
        }

        if (CurrentState == newState) return;

        CurrentState?.Exit(_context);
        CurrentState = newState;
        CurrentState.Enter(_context);
    }

    public void Update() => CurrentState?.Update(_context);
}
