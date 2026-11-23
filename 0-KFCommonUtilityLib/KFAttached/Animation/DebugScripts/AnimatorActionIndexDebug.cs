using UnityEngine;

public class AnimatorActionIndexDebug : StateMachineBehaviour
{
    private static readonly int ActionIndexHash = Animator.StringToHash("ExecutingActionIndex");
    private static readonly int WeaponFireHash = Animator.StringToHash("WeaponFire");

    public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
    {
        Log.Out($"StateMachine enter, Animator action index: {animator.GetWrappedInt(ActionIndexHash)}");
    }

    public override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
    {
        Log.Out($"StateMachine exit, Animator action index: {animator.GetWrappedInt(ActionIndexHash)}");
    }

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Log.Out($"State entered!");
    }

    public override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.GetWrappedBool(WeaponFireHash))
        {
            Log.Out($"OnStateMove: Fire trigger set, Animator action index: {animator.GetWrappedInt(ActionIndexHash)}");
        }
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.GetWrappedBool(WeaponFireHash))
        {
            Log.Out($"OnStateUpdate: Fire trigger set, Animator action index: {animator.GetWrappedInt(ActionIndexHash)}");
        }
    }
}