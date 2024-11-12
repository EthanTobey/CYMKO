using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlignMelee : StateMachineBehaviour {

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        //this feels wildly inefficient, but couldn't come up with a better way to keep the two animations from separating in odd cases
        Animation meleeAnim = animator.transform.parent.GetComponentInChildren<Animation>();
        meleeAnim.Stop();
        meleeAnim.Play();
    }

}
