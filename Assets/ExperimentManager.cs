using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Audio;
using System;
using DataClasses;
using UnityEngine.UI;
using System.Linq;

public enum ExperimentPhase 
{ 
    Start,
    Stimulus,
    Response,
    End,
    numberOfElements
}
[Serializable]
public class ExpermentState : ICloneable
{
    public bool experimentActive = true;
    public ExperimentPhase experimentPhase = ExperimentPhase.Start;
    public object Clone()
    {
        return MemberwiseClone();
    }
}

[Serializable]
public class UIElements {
    public GameObject startText;
    public GameObject responseText;
    public GameObject endText;

}
public class ExperimentInstance
{
    public VideoClip videoClip;
    public AudioClip videoSoundTrack;
    public AudioClip soundClip;
    public float acceptabilityScore;
    public string category;
}
public class ExperimentManager : MonoBehaviour
{
    public string participant;
    private DataTools dt;
    public bool experimentActive;
    public int experimentIndex = 0;
    public ExpermentState experimentState;
    private ExpermentState lastState;
    public List<VideoClip> videoClips;
    public List<AudioClip> videoSoundTracks;
    public List<AudioClip> soundClips;
    public List<AudioClip> idealClips;
    private List<ExperimentInstance> experimentInstances;
    public Material neutralSkybox;
    public Material videoSkybox;
    public VideoPlayer videoPlayer;
    public AudioSource videoSoundtrackSource;
    public AudioSource soundSource;
    public UIElements uiElements;
    public Dictionary<string, object> masterEventList;
    public Slider acceptabilitySlider;
    private float timer;
    void CleanUp() { }

    void StopAll()
    {
        videoPlayer.Stop();

        videoSoundtrackSource.Stop();

        soundSource.Stop();
    }


    void PlayAll()
    {
        videoPlayer.Play();

        videoSoundtrackSource.Play();

        soundSource.Play();
    }
    void SetupNeutral() {
        RenderSettings.skybox = neutralSkybox;
        StopAll();
    }

    public void SetupStimulus() {
        experimentState.experimentPhase = ExperimentPhase.Stimulus;
        RenderSettings.skybox = videoSkybox;

        StopAll();

        ExperimentInstance exp = experimentInstances[experimentIndex];
        videoPlayer.clip = exp.videoClip;
        videoSoundtrackSource.clip = exp.videoSoundTrack;
        soundSource.clip = exp.soundClip;

        uiElements.startText.SetActive(false);
        uiElements.responseText.SetActive(false);
        uiElements.endText.SetActive(false);
        PlayAll();
    }

    public void SetupResponse() {
        experimentState.experimentPhase = ExperimentPhase.Response;
        RenderSettings.skybox = neutralSkybox;
        StopAll();
        uiElements.startText.SetActive(false);
        uiElements.responseText.SetActive(true);
        uiElements.endText.SetActive(false);
    }

    public void SetupPhase(int experimentPhase) {
        SetupPhase((ExperimentPhase)experimentPhase);
    }
    public void SetupPhase(ExperimentPhase experimentPhase)
    {
        Debug.Log("Setting up " + experimentPhase.ToString());
        timer = 0f;
        switch (experimentPhase)
        {
            case ExperimentPhase.Start:
                SetupNeutral();
                uiElements.startText.SetActive(true);
                uiElements.responseText.SetActive(false);
                uiElements.endText.SetActive(false);
                break;

            case ExperimentPhase.Stimulus:
                SetupStimulus();
               
                break;

            case ExperimentPhase.Response:
                SetupResponse();
                break;

            case ExperimentPhase.End:
                SetupResponse();
                uiElements.startText.SetActive(false);
                uiElements.responseText.SetActive(false);
                uiElements.endText.SetActive(true);
                break;


            case ExperimentPhase.numberOfElements:
                Debug.LogError("Not a valid input to this switch");
                break;
        }
    }

    public void UpdateExperimentInstanceAcceptabilityScore() {
        experimentInstances[experimentIndex].acceptabilityScore = acceptabilitySlider.value;
    }
    public void RecordData() {
        CSVWriter csvWriter = GetComponent<CSVWriter>();
        List<string> dataLine = new List<string>();
        dataLine.Add(participant);
        dataLine.Add(experimentInstances[experimentIndex].videoClip.name);
        dataLine.Add(experimentInstances[experimentIndex].soundClip.name);
        dataLine.Add(experimentInstances[experimentIndex].category);
        dataLine.Add(experimentInstances[experimentIndex].acceptabilityScore.ToString());
        List<List<string>> dataFrame = new List<List<string>>();
        dataFrame.Add(dataLine);
        csvWriter.WriteCSV(dataFrame, false);
        experimentIndex++;
         acceptabilitySlider.value = 2.5f;
        if(experimentIndex>=experimentInstances.Count) {
            SetupPhase(ExperimentPhase.End);
        }
        else {
            SetupPhase(ExperimentPhase.Stimulus);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        experimentIndex = 0;
        DateTime currentTime = DateTime.Now;
        participant = currentTime.ToString("yyyy-MM-dd-HH-mm");
        CSVWriter csv = GetComponent<CSVWriter>();
        csv.fileName = participant+csv.fileName;
        csv.Init("acceptability_score");
        timer = 0f;
        lastState = new ExpermentState();

        experimentInstances = new List<ExperimentInstance>();
        string[] categories = new string[] {"A", "B"};
        
        for (int i = 0; i < videoClips.Count; i++) {
            for (int ii = 0; ii < soundClips.Count; ii++) {
                foreach(string category in categories){
                    ExperimentInstance exp = new ExperimentInstance();
                    exp.acceptabilityScore = 3;
                    if(category == "A")
                        exp.soundClip = soundClips[ii];
                    if(category == "B")
                        exp.soundClip = idealClips[ii];
                    exp.category = category;    
                    exp.videoSoundTrack = videoSoundTracks[i];
                    exp.videoClip = videoClips[i];
                    experimentInstances.Add(exp);
                    Debug.Log(soundClips[i].name + videoClips[i].name + videoSoundTracks[i].name);
                } 
            }
        }
        
        ExperimentInstance[] experimentArray= experimentInstances.ToArray();
        dt = new DataTools();
        dt.Shuffle(experimentArray);
        experimentInstances = experimentArray.ToList();
        SetupPhase(experimentState.experimentPhase);
        Debug.Log("experiment has "+experimentInstances.Count.ToString()+" conditions");
    }

    // Update is called once per frame
    void Update()
    {
        if (experimentState.experimentPhase == ExperimentPhase.Stimulus) {
            timer+=Time.deltaTime;
        }
        if(timer>30f) {
            experimentState.experimentPhase = ExperimentPhase.Response;
        }
        if (experimentState.experimentPhase!=lastState.experimentPhase)
        {
            SetupPhase(experimentState.experimentPhase);
        }
        if (!experimentState.experimentActive)
            CleanUp();
        lastState = (ExpermentState)experimentState.Clone();
    }
}
