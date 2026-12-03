namespace Kairo.Core
{
    public interface IGameState
    {
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }

    /// <summary>Máquina reutilizável. A classe proprietária decide quando chamar Tick.</summary>
    public sealed class GameStateMachine<TState> where TState : class, IGameState
    {
        public TState Current { get; private set; }

        public void ChangeState(TState next)
        {
            if (ReferenceEquals(Current, next))
                return;

            TState previous = Current;
            previous?.Exit();
            Current = next;
            Current?.Enter();
        }

        public void Tick(float deltaTime)
        {
            Current?.Tick(deltaTime);
        }

        public void Clear()
        {
            Current?.Exit();
            Current = null;
        }
    }
}
