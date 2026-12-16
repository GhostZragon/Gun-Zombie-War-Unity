using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public class VertexAnimationBakerWindow : EditorWindow
{
    [SerializeField] private Animator animator;
    [SerializeField] private SkinnedMeshRenderer meshRenderer;
    [SerializeField] private AnimationClip animationClip;
    [SerializeField] private int sampleRate = 30;
    [SerializeField] private DefaultAsset outputFolder;
    [SerializeField] private string outputName = "";
    private Texture2D bakedTexture;
    [MenuItem("Tools/Animation/Vertex Animation Baker")]
    private static void Open()
    {
        var window = GetWindow<VertexAnimationBakerWindow>();
        window.titleContent = new GUIContent("VAT Baker");
        window.minSize = new Vector2(380, 480);
        window.Show();
    }
    private void OnGUI()
    {
        DrawSourceSettings();
        EditorGUILayout.Space(12);
        DrawBakeSettings();
        EditorGUILayout.Space(12);
        DrawBakeInformation();
        EditorGUILayout.Space(12);
        DrawBakeButton();
        DrawResult();
    }
    private void DrawSourceSettings()
    {
        EditorGUILayout.LabelField(
            "Source Settings",
            EditorStyles.boldLabel);
        EditorGUI.BeginChangeCheck();
        animator = (Animator)EditorGUILayout.ObjectField(
            "Animator",
            animator,
            typeof(Animator),
            true);
        if (EditorGUI.EndChangeCheck())
        {
            meshRenderer = animator != null
                ? animator.GetComponentInChildren<SkinnedMeshRenderer>(true)
                : null;
        }
        meshRenderer =
            (SkinnedMeshRenderer)EditorGUILayout.ObjectField(
                "Skinned Mesh",
                meshRenderer,
                typeof(SkinnedMeshRenderer),
                true);
        animationClip =
            (AnimationClip)EditorGUILayout.ObjectField(
                "Animation Clip",
                animationClip,
                typeof(AnimationClip),
                false);
        if (GUILayout.Button("Auto Find Components"))
        {
            FindComponents();
        }
    }
    private void DrawBakeSettings()
    {
        EditorGUILayout.LabelField(
            "Bake Settings",
            EditorStyles.boldLabel);
        sampleRate = EditorGUILayout.IntSlider(
            "Sample Rate",
            sampleRate,
            1,
            120);
        outputFolder =
            (DefaultAsset)EditorGUILayout.ObjectField(
                "Output Folder",
                outputFolder,
                typeof(DefaultAsset),
                false);
        outputName = EditorGUILayout.TextField(
            "Output Name",
            outputName);
        EditorGUILayout.LabelField(
            "Final Name",
            GetOutputName() + ".asset");
    }
    private void DrawBakeInformation()
    {
        EditorGUILayout.LabelField(
            "Bake Information",
            EditorStyles.boldLabel);
        if (!Validate(out var error))
        {
            EditorGUILayout.HelpBox(
                error,
                MessageType.Warning);
            return;
        }
        var vertexCount = meshRenderer.sharedMesh.vertexCount;
        var frameCount = Mathf.Max(
            1,
            Mathf.CeilToInt(animationClip.length * sampleRate));
        // RGBAHalf: 4 channels * 2 bytes.
        var memoryBytes = (long)vertexCount * frameCount * 8;
        using (new EditorGUILayout.VerticalScope(
                   EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField(
                "Vertex Count",
                vertexCount.ToString("N0"));
            EditorGUILayout.LabelField(
                "Clip Duration",
                $"{animationClip.length:F2}s");
            EditorGUILayout.LabelField(
                "Frame Count",
                frameCount.ToString());
            EditorGUILayout.LabelField(
                "Texture Size",
                $"{vertexCount} x {frameCount}");
            EditorGUILayout.LabelField(
                "Texture Format",
                "RGBAHalf");
            EditorGUILayout.LabelField(
                "Texture Memory",
                $"{memoryBytes / (1024f * 1024f):F2} MiB");
        }
    }
    private void DrawBakeButton()
    {
        using (new EditorGUI.DisabledScope(!Validate(out _)))
        {
            if (GUILayout.Button(
                    "Bake Vertex Animation",
                    GUILayout.Height(36)))
            {
                BakeAnimation();
            }
        }
    }
    private void DrawResult()
    {
        if (bakedTexture == null)
            return;
        EditorGUILayout.Space(10);
        EditorGUILayout.HelpBox(
            "Animation baked successfully.",
            MessageType.Info);
        EditorGUILayout.ObjectField(
            "Baked Texture",
            bakedTexture,
            typeof(Texture2D),
            false);
        if (GUILayout.Button("Show In Project"))
        {
            EditorGUIUtility.PingObject(bakedTexture);
        }
    }
    private void FindComponents()
    {
        var selected = Selection.activeGameObject;
        if (selected == null)
            return;
        animator = selected.GetComponentInParent<Animator>();
        if (animator == null)
        {
            animator = selected
                .GetComponentInChildren<Animator>(true);
        }
        if (animator == null)
            return;
        meshRenderer = animator
            .GetComponentInChildren<SkinnedMeshRenderer>(true);
        var controller = animator.runtimeAnimatorController;
        if (controller != null &&
            controller.animationClips.Length > 0 &&
            animationClip == null)
        {
            animationClip = controller.animationClips[0];
        }
    }
    private bool Validate(out string error)
    {
        error = null;
        if (animator == null)
            error = "Assign an Animator.";
        else if (EditorUtility.IsPersistent(animator))
            error = "Select an Animator from the scene.";
        else if (animator.runtimeAnimatorController == null)
            error = "Assign an Animator Controller.";
        else if (meshRenderer == null)
            error = "Assign a SkinnedMeshRenderer.";
        else if (meshRenderer.sharedMesh == null)
            error = "SkinnedMeshRenderer has no mesh.";
        else if (meshRenderer.sharedMesh.vertexCount == 0)
            error = "Mesh has no vertices.";
        else if (meshRenderer.transform != animator.transform &&
                 !meshRenderer.transform.IsChildOf(animator.transform))
            error = "Renderer must belong to the Animator hierarchy.";
        else if (animationClip == null)
            error = "Assign an AnimationClip.";
        else if (AnimationMode.InAnimationMode())
            error = "Exit Animation Preview before baking.";
        else if (outputFolder != null &&
                 !AssetDatabase.IsValidFolder(GetOutputFolder()))
            error = "Invalid output folder.";
        if (error != null)
            return false;
        var vertexCount = meshRenderer.sharedMesh.vertexCount;
        var frameCount = Mathf.Max(
            1,
            Mathf.CeilToInt(animationClip.length * sampleRate));
        if (vertexCount > SystemInfo.maxTextureSize ||
            frameCount > SystemInfo.maxTextureSize)
        {
            error = "Texture exceeds the maximum texture size.";
            return false;
        }
        return true;
    }
    private string GetOutputFolder()
    {
        return outputFolder != null
            ? AssetDatabase.GetAssetPath(outputFolder)
            : "Assets";
    }
    private string GetOutputName()
    {
        var name = outputName;
        if (string.IsNullOrWhiteSpace(name))
        {
            name = animationClip != null
                ? $"VAT_{animationClip.name}"
                : "VAT_Animation";
        }
        foreach (var character in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(character, '_');
        }
        return name.Replace('/', '_').Replace('\\', '_');
    }
    private void BakeAnimation()
    {
        if (!Validate(out var error))
        {
            Debug.LogError(error);
            return;
        }
        var snapshot = new Mesh
        {
            name = "VAT_TemporarySnapshot"
        };
        bakedTexture = null;
        try
        {
            var assetPath =
                $"{GetOutputFolder()}/{GetOutputName()}.asset";
            bakedTexture = VertexAnimationBaker.Bake(
                animator,
                meshRenderer,
                animationClip,
                snapshot,
                assetPath,
                sampleRate);
            EditorGUIUtility.PingObject(bakedTexture);
            Debug.Log(
                $"VAT baked: {AssetDatabase.GetAssetPath(bakedTexture)}");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorUtility.DisplayDialog(
                "Bake Failed",
                exception.Message,
                "OK");
        }
        finally
        {
            DestroyImmediate(snapshot);
            EditorUtility.ClearProgressBar();
        }
    }
}
