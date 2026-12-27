using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CloudPawsTools
{
    const string Game = "Assets/Scenes/GameScene.unity";
    const string Clear = "Assets/Scenes/ClearScene.unity";
    const string Folder = "Assets/Animations/";
    const string FirstRun = "Library/CloudPaws-first-run.txt";

    // 在全新專案中，用目前的 Unity 版本建立原生 Sprite 動畫綁定。
    [InitializeOnLoadMethod]
    static void OnLoad() { EditorApplication.delayCall += FirstImport; }

    static void FirstImport()
    {
        if (System.IO.File.Exists(FirstRun) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isUpdating || EditorApplication.isCompiling)
        {
            EditorApplication.delayCall += FirstImport;
            return;
        }
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Game)) return;
        Rebind();
        Scene active = SceneManager.GetActiveScene();
        if (active.IsValid() && string.IsNullOrEmpty(active.path) && !active.isDirty && SceneManager.sceneCount == 1)
            EditorSceneManager.OpenScene(Game);
        System.IO.File.WriteAllText(FirstRun, "Cloud Paws");
    }

    static void Clip(AnimatorStateMachine machine, string stateName, float[] times, params string[] frames)
    {
        string path = Folder + stateName + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (!clip) throw new InvalidOperationException("Missing animation clip " + path);
        var keys = new ObjectReferenceKeyframe[frames.Length];
        for (int i = 0; i < frames.Length; i++)
        {
            string png = "Assets/Art/cat_" + frames[i] + ".png";
            var image = AssetDatabase.LoadAssetAtPath<Sprite>(png);
            if (!image) throw new InvalidOperationException("Missing sprite " + png);
            keys[i] = new ObjectReferenceKeyframe { time = times[i], value = image };
        }
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        var state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == stateName);
        if (!state) state = machine.AddState(stateName);
        state.motion = clip;
        if (stateName == "Idle") machine.defaultState = state;
        EditorUtility.SetDirty(state);
        EditorUtility.SetDirty(clip);
    }

    [MenuItem("Cloud Paws/Rebind Sprite Animations")]
    public static void Rebind()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder + "Cat.controller");
        var machine = controller.layers[0].stateMachine;
        Clip(machine, "Idle", new[]{0f, 2.7f, 2.83f, 3.5f}, "idle","blink","idle","idle");
        Clip(machine, "Walk", new[]{0f, .1f, .2f, .3f, .4f}, "walk1","walk2","walk3","walk2","walk1");
        Clip(machine, "Air", new[]{0f, .5f}, "jump","jump");
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Cloud Paws/Check Game")]
    public static void Check()
    {
        if (EditorApplication.isPlaying || SceneManager.GetActiveScene().path != Game)
            throw new InvalidOperationException("Stop playback and open GameScene first.");
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Require(scenes.Contains(Game) && scenes.Contains(Clear), "Scene List");
        var p = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
        var b = UnityEngine.Object.FindFirstObjectByType<Butterfly>();
        var camera = UnityEngine.Object.FindFirstObjectByType<CameraFollow>();
        Require(p && b && camera && camera.player == p && b.player == p, "Scene references");
        Require(b.GetComponent<BoxCollider2D>().isTrigger && b.route.Length == 13, "Goal");
        Require(camera.numbers.Length == 13 && camera.numbers.All(s => s != null), "Progress sprites");
        var rb = p.GetComponent<Rigidbody2D>();
        Require(rb.bodyType == RigidbodyType2D.Dynamic && rb.gravityScale == 3f &&
            rb.freezeRotation && p.GetComponent<BoxCollider2D>().enabled, "Player physics");
        var ctl = p.GetComponent<Animator>().runtimeAnimatorController;
        Require(ctl && ctl.animationClips.Any(c => c.name == "Walk" && c.isLooping), "Walk animation");
        Require(p.startCloud == b.route[0], "Start cloud");
        float g = -Physics2D.gravity.y * rb.gravityScale;
        float step = Time.fixedDeltaTime;
        float v = p.jumpImpulse / rb.mass - .5f * g * step;
        for (int i = 0; i < b.route.Length; i++)
        {
            var c = b.route[i];
            Require(c && c.index == i && c.GetComponent<BoxCollider2D>().usedByEffector &&
                c.GetComponent<PlatformEffector2D>().useOneWay &&
                c.GetComponent<Rigidbody2D>().bodyType == RigidbodyType2D.Static, "Cloud " + i);
            if (i == 0) continue;
            var d = c.transform.position - b.route[i-1].transform.position;
            float disc = v*v - 2*g*d.y;
            Require(disc > 0 && Mathf.Abs(d.x) <= p.speed*(v+Mathf.Sqrt(disc))/g, "Reach cloud " + i);
        }
        Debug.Log("Cloud Paws • OK   12 jumps, physics, goal, animation and scene list.");
    }
    static void Require(bool ok, string item)
    {
        if (!ok) throw new InvalidOperationException("Cloud Paws • Check " + item);
    }
}
