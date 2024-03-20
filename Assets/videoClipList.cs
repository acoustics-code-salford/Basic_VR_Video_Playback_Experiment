using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
public class videoClipList : MonoBehaviour
{
    public bool settingClip = false;
    public int clipIndex;
    public List<VideoClip> videoClips;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (settingClip)
            SetClip(clipIndex % videoClips.Count);
        
    }

    public void SetClip(int index) {
        VideoPlayer player = GetComponent<VideoPlayer>();
        player.Stop();
        player.clip = videoClips[index];
        player.Play();
        settingClip = false;
    }

}
