namespace Peacock.Enemies.StateMachine
{
    /// <summary>
    /// Interface for all enemy AI states.
    /// Each state is a self-contained behaviour — no switch-case spaghetti.
    /// </summary>
    public interface IState
    {
        /// <summary>Called once when entering this state.</summary>
        void Enter();

        /// <summary>Called every frame (Update equivalent).</summary>
        void Tick(float deltaTime);

        /// <summary>Called every physics frame (FixedUpdate equivalent).</summary>
        void FixedTick(float fixedDeltaTime);

        /// <summary>Called once when leaving this state.</summary>
        void Exit();
    }
}
