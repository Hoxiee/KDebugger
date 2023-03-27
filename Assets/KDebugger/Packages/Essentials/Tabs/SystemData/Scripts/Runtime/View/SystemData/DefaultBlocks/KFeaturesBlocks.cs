using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks
{
    public sealed class KFeaturesBlocks
    {
        private int _sortOrder;
        
        public KFeaturesBlocks(KTabSystemControl tab)
        {
            _sortOrder = tab.Settings.DefaultSortOrder + 500;
        
            tab.AddLabel("Features", _sortOrder++);

            _sortOrder += 10;

            Setup_DeviceFeatures(tab);
            Setup_GraphicsFeatures(tab);
        }

        private void Setup_DeviceFeatures(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Device Features", new[]
            {
                KInfoEntry.Field("Audio", SystemInfo.supportsAudio),
                KInfoEntry.Field("Accelerometer", SystemInfo.supportsAccelerometer),
                KInfoEntry.Field("Location", SystemInfo.supportsLocationService),
                KInfoEntry.Field("Gyroscope", SystemInfo.supportsGyroscope),
                KInfoEntry.Field("Vibration", SystemInfo.supportsVibration),
            }, _sortOrder++);
        }

        private void Setup_GraphicsFeatures(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Graphics Features", new[]
            {
                KInfoEntry.Field("UV Starts at top", SystemInfo.graphicsUVStartsAtTop),
                KInfoEntry.Field("Shader Level", SystemInfo.graphicsShaderLevel),
                KInfoEntry.Field("Multi Threaded", SystemInfo.graphicsMultiThreaded),
                KInfoEntry.Field("Hidden Service Removal (GPU)", SystemInfo.hasHiddenSurfaceRemovalOnGPU),
                KInfoEntry.Field("Uniform Array Indexing (Fragment Shaders)", SystemInfo.hasDynamicUniformArrayIndexingInFragmentShaders),
                KInfoEntry.Field("Shadows", SystemInfo.supportsShadows),
                KInfoEntry.Field("Raw Depth Sampling (Shadows)", SystemInfo.supportsRawShadowDepthSampling),
                KInfoEntry.Field("Motion Vectors", SystemInfo.supportsMotionVectors),
                KInfoEntry.Field("3D Textures", SystemInfo.supports3DTextures),
                KInfoEntry.Field("2D Array Textures", SystemInfo.supports2DArrayTextures),
                KInfoEntry.Field("3D Render Textures", SystemInfo.supports3DRenderTextures),
                KInfoEntry.Field("Cubemap Array Textures", SystemInfo.supportsCubemapArrayTextures),
                KInfoEntry.Field("Copy Texture Support", SystemInfo.copyTextureSupport),
                KInfoEntry.Field("Compute Shaders", SystemInfo.supportsComputeShaders),
                KInfoEntry.Field("Instancing", SystemInfo.supportsInstancing),
                KInfoEntry.Field("Hardware Quad Topology", SystemInfo.supportsHardwareQuadTopology),
                KInfoEntry.Field("32-bit index buffer", SystemInfo.supports32bitsIndexBuffer),
                KInfoEntry.Field("Sparse Textures", SystemInfo.supportsSparseTextures),
                KInfoEntry.Field("Render Target Count", SystemInfo.supportedRenderTargetCount),
                KInfoEntry.Field("Separated Render Targets Blend", SystemInfo.supportsSeparatedRenderTargetsBlend),
                KInfoEntry.Field("Multisampled Textures", SystemInfo.supportsMultisampledTextures),
                KInfoEntry.Field("Texture Wrap Mirror Once", SystemInfo.supportsTextureWrapMirrorOnce),
                KInfoEntry.Field("Reversed Z Buffer", SystemInfo.usesReversedZBuffer)
            }, _sortOrder++);
        }
    }
}