#if NotEditor
using KFCommonUtilityLib;
#endif
using UnityEngine;

public class AnimatorBlockingStateMachine : StateMachineBehaviour
{
    public string StartStateTag = "BlockingStart";
    public string ExitStateTag = "BlockingExit";
    public string ExitTransitionTag = "BlockingExitTransition";
    private readonly int isBlockingRunningHash = Animator.StringToHash("IsBlockingRunning");
#if NotEditor
    private EntityPlayerLocal player;
    private IAnimatorWrapper weapon;
    private ItemModuleMultiItem.MultiItemInvData multiInvData;
    private ItemActionBlocking.ItemActionBlockingData blockingData;

    public void CheckAction(Animator animator)
    {
        multiInvData = null;
        blockingData = null;
        player = animator.GetLocalPlayerInParent();
        if (!player)
            return;
        
        var targets = AnimationRiggingManager.GetActiveRigTargetsFromPlayer(player);
        if (!targets)
            return;
        
        if (ItemClassModuleProcessor.IsDataModuleContainerFor(targets.InventoryData, out multiInvData))
        {
            blockingData = multiInvData.boundInvData?.actionData?[2] as ItemActionBlocking.ItemActionBlockingData;
        }
    }

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        weapon = animator.GetItemAnimatorWrapper();
        animator.SetWrappedBool(isBlockingRunningHash, true);
        CheckAction(animator);
        if (blockingData != null)
        {
            if (stateInfo.IsTag(StartStateTag))
            {
                blockingData.isBlockingRunning = true;
                blockingData.isBlockingExited = false;
                blockingData.blockingBeginTime = Time.time;
                FireBlockingEvent(CustomEnums.onSelfBlockingStart);
                //Log.Out($"Entering blocking state.");
            }
            else if (stateInfo.IsTag(ExitStateTag))
            {
                blockingData.isBlockingRunning = false;
                blockingData.isBlockingExited = false;
                FireBlockingEvent(CustomEnums.onSelfBlockingStop);
                //Log.Out($"Entering exit state.");
            }
        }
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (blockingData is { isBlockingExited: false } && stateInfo.IsTag(ExitStateTag) && weapon.IsInTransition(layerIndex) && weapon.GetAnimatorTransitionInfo(layerIndex).IsUserName(ExitTransitionTag) && !weapon.GetNextAnimatorStateInfo(layerIndex).IsTag(StartStateTag))
        {
            blockingData.isBlockingRunning = false;
            blockingData.isBlockingExited = true;
            blockingData.blockingBeginTime = 0f;
            FireBlockingEvent(CustomEnums.onSelfBlockingExit);
            //Log.Out($"Exiting blocking state from transition.");
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetWrappedBool(isBlockingRunningHash, false);
        if (blockingData is { isBlockingExited: false } && stateInfo.IsTag(ExitStateTag) && !weapon.GetCurrentAnimatorStateInfo(layerIndex).IsTag(StartStateTag))
        {
            blockingData.isBlockingRunning = false;
            blockingData.isBlockingExited = true;
            blockingData.blockingBeginTime = 0f;
            FireBlockingEvent(CustomEnums.onSelfBlockingExit);
            //Log.Out($"Exiting blocking state from exit.");
        }
    }

    private void FireBlockingEvent(MinEventTypes eventType)
    {
        ItemActionData prevData = player.MinEventContext.ItemActionData;
        multiInvData.SetBoundParams(syncModel: true);
        player.MinEventContext.ItemActionData = blockingData;
        player.FireEvent(eventType, true);
        multiInvData.RestoreParams(false);
        player.MinEventContext.ItemActionData = prevData;
    }
#endif
}