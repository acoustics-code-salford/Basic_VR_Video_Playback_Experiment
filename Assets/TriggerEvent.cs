using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class TriggerEvent : MonoBehaviour {
    public InputActionReference leftTrigger;
    public InputActionReference rightTrigger;
    public ExperimentManager experimentManager;
    private CSVWriter csvWriter;


    private void Awake() {
       //add Pressed() to action reference list
        leftTrigger.action.performed += Pressed;
        rightTrigger.action.performed += Pressed;
        experimentManager = GetComponent<ExperimentManager>();
        csvWriter = GetComponent<CSVWriter>();
    }

    
    private void OnDestroy() {

        leftTrigger.action.performed -= Pressed;
        rightTrigger.action.performed -= Pressed;
    }

    private void Pressed(InputAction.CallbackContext context) {
        if (!experimentManager.experimentActive)
            return;
        //TODO: 
        /*
        - get distances to target emitter from maincamera
        - get time since instantiation
        - get background noise level (if we are modifying that)
        */

        List<string> dataLine = new List<string>();
        dataLine.Add("xxx");

        List<List<string>> dataframe = new List<List<string>>();
        dataframe.Add(dataLine);
        csvWriter.WriteCSV(dataframe, false);
    }
}