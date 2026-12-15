// Plays the cutting animation whenever CuttingCounter raises OnCut.
// Unlike SelectedCounterVisual, which shows the counter highlight,
// this script controls the cutting animation.
// Attach it to the same GameObject as the Animator.
// The Animator Controller must have a Trigger parameter named "Cut".
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounterVisual : MonoBehaviour {


    private const string CUT = "Cut";


    [SerializeField] private CuttingCounter cuttingCounter;


    private Animator animator;


    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Start() {
        cuttingCounter.OnCut += CuttingCounter_OnCut;
    }

    private void CuttingCounter_OnCut(object sender, System.EventArgs e) {
        animator.SetTrigger(CUT);
    }

}