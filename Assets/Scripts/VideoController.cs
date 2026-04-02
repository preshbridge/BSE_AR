using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoEnd;
        }
    }

    // Called when button is pressed
    public void OnVideoButtonPressed()
    {
        if (videoPlayer == null) return;

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
        }
        else
        {
            // If video reached end, restart it
            if (videoPlayer.frame >= (long)videoPlayer.frameCount)
            {
                videoPlayer.Stop();
            }

            videoPlayer.Play();
        }
    }

    // When video finishes
    void OnVideoEnd(VideoPlayer vp)
    {
        vp.Stop(); // resets to start so it can play again
    }
}