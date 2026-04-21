using Code.FSM;
using UnityEngine;

namespace Work.Agents.Code
{
    [RequireComponent(typeof(Animator))]
    public class AgentAnimationModule : MonoBehaviour, IAgentModule
    {
        private Agent _owner;
        private Animator _animator;
        private AgentStateModule _stateModule;

        public void Initialize(Agent agent)
        {
            _owner = agent;
            _animator = GetComponent<Animator>();
            _stateModule = _owner.GetModule<AgentStateModule>(true);
        }

        public void SetParam(int animHash, float value) => _animator.SetFloat(animHash, value);
        public void SetParam(int animHash, int value) => _animator.SetInteger(animHash, value);
        public void SetParam(int animHash, bool value) => _animator.SetBool(animHash, value);
        public void SetTrigger(int animHash) => _animator.SetTrigger(animHash);

        public void SetAnimationController(AnimatorOverrideController controller)
        {
            _animator.runtimeAnimatorController = controller;
        }

        public float GetStateLength(int layer = 0)
        {
            if (_animator == null) return 0f;

            if (_animator.IsInTransition(layer))
            {
                AnimatorStateInfo nextInfo = _animator.GetNextAnimatorStateInfo(layer);
                if (nextInfo.length > 0f)
                {
                    return nextInfo.length;
                }
            }

            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(layer);
            if (info.length > 0f)
            {
                return info.length;
            }

            AnimatorClipInfo[] clips = _animator.GetCurrentAnimatorClipInfo(layer);
            if (clips.Length > 0 && clips[0].clip != null)
            {
                return clips[0].clip.length;
            }

            return 0f;
        }

        public void AnimationEvent(AnimationEventType eventType)
        {
            _stateModule?.TriggerEvent(eventType);
        }

        public void SetAgentLayer(int layer)
        {
            _owner.gameObject.layer = layer;
        }
    }
}