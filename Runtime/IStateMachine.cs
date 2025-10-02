namespace Com.LuisLabs.StateMachine
{
    public interface IStateMachine
    {
        public IState CurrentState { get; set; }

        public void SwitchState(IState newState);
    }
}