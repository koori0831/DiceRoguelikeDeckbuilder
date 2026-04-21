using Work.Agents.Code;
using Work.Core.Utils.EventBus;

namespace Code.FSM
{
    public class State
    {
        protected StateMachine _stateMachine;
        protected Agent _owner;
        protected AgentAnimationModule _animator;
        protected int _animationHash;
        protected bool _isSkillAnimation;

        public State(StateMachine stateMachine, Agent owner, int animationHash, bool isSkillAnimation)
        {
            _stateMachine = stateMachine;
            _owner = owner;
            _animator = _owner.GetModule<AgentAnimationModule>(true);
            _animationHash = animationHash;
            _isSkillAnimation = isSkillAnimation;
        }

        public virtual void Enter()
        {
            if (_animationHash != 0)
            {
                _animator?.SetParam(_animationHash, true);
            }
        }

        public virtual void Exit()
        {
            if (_animationHash != 0)
                _animator?.SetParam(_animationHash, false);
        }

        public virtual void Update()
        {
        }

        public virtual void OnTriggerEnter(AnimationEventType eventType)
        {
        }

        public virtual void Dispose()
        {
        }
    }
}
