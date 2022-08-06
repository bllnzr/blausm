using System;
using UnityEngine;

public class AudioUtils
{
    public static AudioClip Combine(params AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
            return null;

        var length = 0;

        foreach (var t in clips)
        {
            if (t == null)
                continue;

            length += t.samples * t.channels;
        }

        var data = new float[length];
        length = 0;

        foreach (var t in clips)
        {
            if (t == null)
                continue;

            var buffer = new float[t.samples * t.channels];
            t.GetData(buffer, 0);
            //System.Buffer.BlockCopy(buffer, 0, data, length, buffer.Length);
            buffer.CopyTo(data, length);
            length += buffer.Length;
        }

        if (length == 0)
            return null;

        var result = AudioClip.Create(
            "Combine",
            length / 2, 1,
            BuildConfig.Instance.RecordingSampleRate,
            false,
            false);
        result.SetData(data, 0);

        return result;
    }

    public static AudioClip Trim(AudioClip clip, float desiredDuration)
    {
        desiredDuration = Mathf.Min(clip.length, desiredDuration);

        var recordingNew = AudioClip.Create(
            clip.name,
            (int)((desiredDuration) * clip.frequency),
            clip.channels,
            clip.frequency,
            false);

        var data = new float[(int)(desiredDuration * clip.frequency)];
        clip.GetData(data, 0);
        recordingNew.SetData(data, 0);

        return recordingNew;
    }

    public static AudioClip MixTwoClips(AudioClip clipA, AudioClip clipB)
    {
        var floatSamplesA = new float[clipA.samples * clipA.channels];
        var floatSamplesB = new float[clipB.samples * clipB.channels];

        clipA.GetData(floatSamplesA, 0);
        clipB.GetData(floatSamplesB, 0);

        var mixedFloatArray = MixAndClampFloatBuffers(
            floatSamplesA,
            floatSamplesB);

        var result = AudioClip.Create(
            "Combine",
            mixedFloatArray.Length,
            clipA.channels,
            BuildConfig.Instance.RecordingSampleRate,
            false);
        result.SetData(mixedFloatArray, 0);

        return result;
    }

    private static float[] MixAndClampFloatBuffers(float[] bufferA, float[] bufferB)
    {
        var maxLength = Math.Min(
            bufferA.Length,
            bufferB.Length);
        var mixedFloatArray = new float[maxLength];

        for (int i = 0; i < maxLength; i++)
            mixedFloatArray[i] =
                Mathf.Clamp((bufferA[i] + bufferB[i]) / 2, -1.0f, 1.0f);

        return mixedFloatArray;
    }
}