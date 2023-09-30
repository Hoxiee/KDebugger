using UnityEngine;

namespace KDebugger.Tabs.SystemData.Block.BuiltIn
{
    public static class FeaturesDataBlocks
    {
        private static SystemTab.TabAPI _tab;
        private static int _sortIndex;
        
        public static void Install(SystemTab.TabAPI tabAPI, int sortIndexModifier)
        {
            _tab = tabAPI;
            _sortIndex = _tab.TabSettings.DefaultSortIndex + sortIndexModifier;
            
            _tab.AddLabel("Features", _sortIndex++);
            
            _sortIndex += 10;
            
            Setup_DeviceFeatures();
            Setup_GraphicsFeatures();
        }

        private static void Setup_DeviceFeatures()
        {
            _tab.AddTextBlock("Device Features", new[]
            {
                TextDataEntry.Field("Audio", SystemInfo.supportsAudio),
                TextDataEntry.Field("Accelerometer", SystemInfo.supportsAccelerometer),
                TextDataEntry.Field("Location", SystemInfo.supportsLocationService),
                TextDataEntry.Field("Gyroscope", SystemInfo.supportsGyroscope),
                TextDataEntry.Field("Vibration", SystemInfo.supportsVibration),
            }, canAttachOnScreen: false, sortIndex: _sortIndex++);
        }

        private static void Setup_GraphicsFeatures()
        {
            _tab.AddTextBlock("Graphics Features", new[]
            {
                TextDataEntry.Field("UV Starts at top", SystemInfo.graphicsUVStartsAtTop),
                TextDataEntry.Field("Shader Level", SystemInfo.graphicsShaderLevel),
                TextDataEntry.Field("Multi Threaded", SystemInfo.graphicsMultiThreaded),
                TextDataEntry.Field("Hidden Service Removal (GPU)", SystemInfo.hasHiddenSurfaceRemovalOnGPU),
                TextDataEntry.Field("Uniform Array Indexing (Fragment Shaders)", SystemInfo.hasDynamicUniformArrayIndexingInFragmentShaders),
                TextDataEntry.Field("Shadows", SystemInfo.supportsShadows),
                TextDataEntry.Field("Raw Depth Sampling (Shadows)", SystemInfo.supportsRawShadowDepthSampling),
                TextDataEntry.Field("Motion Vectors", SystemInfo.supportsMotionVectors),
                TextDataEntry.Field("3D Textures", SystemInfo.supports3DTextures),
                TextDataEntry.Field("2D Array Textures", SystemInfo.supports2DArrayTextures),
                TextDataEntry.Field("3D Render Textures", SystemInfo.supports3DRenderTextures),
                TextDataEntry.Field("Cubemap Array Textures", SystemInfo.supportsCubemapArrayTextures),
                TextDataEntry.Field("Copy Texture Support", SystemInfo.copyTextureSupport),
                TextDataEntry.Field("Compute Shaders", SystemInfo.supportsComputeShaders),
                TextDataEntry.Field("Instancing", SystemInfo.supportsInstancing),
                TextDataEntry.Field("Hardware Quad Topology", SystemInfo.supportsHardwareQuadTopology),
                TextDataEntry.Field("32-bit index buffer", SystemInfo.supports32bitsIndexBuffer),
                TextDataEntry.Field("Sparse Textures", SystemInfo.supportsSparseTextures),
                TextDataEntry.Field("Render Target Count", SystemInfo.supportedRenderTargetCount),
                TextDataEntry.Field("Separated Render Targets Blend", SystemInfo.supportsSeparatedRenderTargetsBlend),
                TextDataEntry.Field("Multisampled Textures", SystemInfo.supportsMultisampledTextures),
                TextDataEntry.Field("Texture Wrap Mirror Once", SystemInfo.supportsTextureWrapMirrorOnce),
                TextDataEntry.Field("Reversed Z Buffer", SystemInfo.usesReversedZBuffer)
            }, canAttachOnScreen: false, sortIndex: _sortIndex++);
        }
    }
}