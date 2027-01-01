#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class SceneSetup
{
    static SceneSetup()
    {
        EditorApplication.delayCall += EnsureScene;
    }
    static void EnsureScene()
    {
        const string folder="Assets/Scenes";
        if(!Directory.Exists(folder))Directory.CreateDirectory(folder);
        const string path="Assets/Scenes/Bootstrap.unity";
        if(File.Exists(path))return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
        var boot=new GameObject("Runtime Bootstrap");
        boot.AddComponent<RuntimeBootstrapMarker>();
        EditorSceneManager.SaveScene(scene,path);
        AssetDatabase.Refresh();
    }
}
public class RuntimeBootstrapMarker : MonoBehaviour {}
#endif
