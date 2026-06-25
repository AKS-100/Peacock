using UnityEngine;

namespace Peacock.Enemies.StateMachine
{
    /// <summary>
    /// Lightweight, reusable state machine. Not a MonoBehaviour.
    /// Drives IState objects — Enter/Tick/FixedTick/Exit lifecycle.
    ///
    /// Usage (inside an enemy's Awake):
    ///   _stateMachine = new StateMachine();
    ///   _stateMachine.Initialize(new IdleState(this));
    ///
    /// Transition (anywhere):
    ///   _stateMachine.ChangeState(new ChaseState(this));
    /// </summary>
    public class StateMachine
    {
        public IState CurrentState { get; private set; }

        /// <summary>Set the first state. Does not call Exit on a previous state.</summary>
        public void Initialize(IState startState)
        {
            CurrentState = startState;
            CurrentState.Enter();
        }

        /// <summary>Transition to a new state. Calls Exit → Enter.</summary>
        public void ChangeState(IState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }

        public void Tick(float deltaTime)           => CurrentState?.Tick(deltaTime);
        public void FixedTick(float fixedDeltaTime) => CurrentState?.FixedTick(fixedDeltaTime);
    }
}
