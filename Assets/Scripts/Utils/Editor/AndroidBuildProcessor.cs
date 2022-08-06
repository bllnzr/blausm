using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Android;
using UnityEngine;

class AndroidBuildProcessor : IPostGenerateGradleAndroidProject
{

    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        Debug.Log($"[GoudaBuildPreProcess] OnPostGenerateGradleAndroidProject. Path: {path}");

        EditorUtility.RevealInFinder(path);
        var gradlePropertiesFile = path + "/../launcher/gradle.properties";
        var gradleContentsSb = new StringBuilder();

        if (File.Exists(gradlePropertiesFile))
        {
            string gradlePropertiesContent = File.ReadAllText(gradlePropertiesFile);
            gradleContentsSb.Append(gradlePropertiesContent);
            File.Delete(gradlePropertiesFile);
        }

        var writer = File.CreateText(gradlePropertiesFile);
        gradleContentsSb.AppendLine("android.useAndroidX=true");
        gradleContentsSb.AppendLine("android.enableJetifier=true");
        gradleContentsSb.AppendLine("android.enableR8=false");
        gradleContentsSb.AppendLine("android.enableR8.libraries = false");

        writer.Write(gradleContentsSb.ToString());
        writer.Flush();
        writer.Close();

        Debug.LogFormat("[GoudaBuildPreProcess] OnPostGenerateGradleAndroidProject. Final gradle.properties content:\n{0}", gradleContentsSb);
    }
}