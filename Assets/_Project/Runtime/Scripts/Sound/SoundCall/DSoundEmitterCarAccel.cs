using System;
using DShotgun.Sound;
using UnityEngine;

public class DSoundEmitterCarAccel : DSoundEmitter {
    [SerializeField] protected string _param = "CrossFade";
    [SerializeField] protected int _nbOfStates = 5;
    
    private int currentState = 0;
    private float GetStageValue { get => (float)currentState/_nbOfStates; }

    public void NextStage() {
        if (currentState >= _nbOfStates) return;
        
        currentState++;
        SetParameterValue(GetStageValue);
    }
    public void SetParameterValue(float value) {
        if (!soundInstance.isValid()) return;
        
        soundInstance.setParameterByName(_param, value);
        Debug.Log($"STAGE {currentState} : {value}");
    }
}
