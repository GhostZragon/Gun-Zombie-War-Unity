using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class VertexAnimationBaker
{
    public static Texture2D Bake(
        Animator animator,
        SkinnedMeshRenderer renderer,
        AnimationClip clip,
        Mesh snapshot,
        string assetPath,
        int sampleRate = 30)
    {
        if (sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }
        if (AnimationMode.InAnimationMode())
        {
            throw new InvalidOperationException(
                "Exit Animation Preview before baking.");
        }
        if (animator.runtimeAnimatorController == null)
        {
            throw new InvalidOperationException(
                "Assign an Animator Controller before baking.");
        }
        var vertexCount = renderer.sharedMesh.vertexCount;
        var frameCount = Mathf.Max(
            1,
            Mathf.CeilToInt(clip.length * sampleRate));
        if (vertexCount > SystemInfo.maxTextureSize ||
            frameCount > SystemInfo.maxTextureSize)
        {
            throw new InvalidOperationException(
                "Animation map exceeds the texture size limit.");
        }
        var pixels = new Color[checked(vertexCount * frameCount)];
        var vertices = new List<Vector3>(vertexCount);
        AnimationMode.StartAnimationMode();
        try
        {
            for (var frame = 0; frame < frameCount; frame++)
            {
                var cancelled =
                    EditorUtility.DisplayCancelableProgressBar(
                        "Baking Vertex Animation",
                        $"{clip.name}: Frame {frame + 1}/{frameCount}",
                        (float)(frame + 1) / frameCount);
                if (cancelled)
                {
                    throw new OperationCanceledException(
                        "Animation baking cancelled.");
                }
                var time = clip.length * frame / frameCount;
                AnimationMode.BeginSampling();
                try
                {
                    AnimationMode.SampleAnimationClip(
                        animator.gameObject,
                        clip,
                        time);
                }
                finally
                {
                    AnimationMode.EndSampling();
                }
                renderer.BakeMesh(snapshot);
                snapshot.GetVertices(vertices);
                var rowStart = frame * vertexCount;
                for (var vertex = 0; vertex < vertexCount; vertex++)
                {
                    var position = vertices[vertex];
                    pixels[rowStart + vertex] = new Color(
                        position.x,
                        position.y,
                        position.z,
                        1f);
                }
            }
        }
        finally
        {
            AnimationMode.StopAnimationMode();
            EditorUtility.ClearProgressBar();
        }
        var texture = new Texture2D(
            vertexCount,
            frameCount,
            TextureFormat.RGBAHalf,
            mipChain: false,
            linear: true)
        {
            name = $"VAT_{clip.name}",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        try
        {
            texture.SetPixels(pixels);
            texture.Apply(
                updateMipmaps: false,
                makeNoLongerReadable: true);
            var uniquePath =
                AssetDatabase.GenerateUniqueAssetPath(assetPath);
            AssetDatabase.CreateAsset(texture, uniquePath);
            AssetDatabase.SaveAssets();
            return texture;
        }
        catch
        {
            if (!AssetDatabase.Contains(texture))
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }
            throw;
        }
    }
}
