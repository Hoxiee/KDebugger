using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.Utility;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace Kato.KDebugger.Tabs.System
{
    public sealed class KTabSystemControl : KTabControl
    {
        [SerializeField] private RectTransform _infoBlocksContainer;

        private KInfoBlock _infoBlockPrefab;
        
        private readonly Dictionary<string, KInfoBlock> _blocks = new Dictionary<string, KInfoBlock>();

        public const string TabId = "kdebugger.system";

        public override string Id => TabId;

        private void Awake()
        {
            AddDefaultInfoBlocks();
        }

        public void ShowInfoBlock(string title)
        {
            if (!_blocks.ContainsKey(title.ToLower())) return;

            _blocks[title].gameObject.SetActive(true);
        }

        public void HideInfoBlock(string title)
        {
            if (!_blocks.ContainsKey(title.ToLower())) return;

            _blocks[title].gameObject.SetActive(false);
        }

        public void AddInfoBlock(string category, IList<KInfoEntry> infoEntries, int sortOrder = -1, float refreshTime = 0)
        {
            if (_blocks.ContainsKey(category.ToLower())) return;

            _infoBlockPrefab ??= Resources.Load<KInfoBlock>(KTabSystemConst.InfoBlockPath);

            var infoBlock = Instantiate(_infoBlockPrefab, _infoBlocksContainer, false);

            infoBlock.Setup(category, infoEntries, sortOrder, refreshTime);

            _blocks.Add(category.ToLower(), infoBlock);

            SortBlocks();
        }

        public void RemoveInfoBlock(string category)
        {
            if (!_blocks.ContainsKey(category.ToLower())) return;

            Destroy(_blocks[category].gameObject);

            _blocks.Remove(category);

            SortBlocks();
        }

        private void AddDefaultInfoBlocks()
        {
            if (KSettings.Instance.TabSettings.System.InfoBlocks == DefaultInfoBlocks.None) return;

#if ENABLE_IL2CPP
            const bool il2CPP = true;
#else
            const bool il2CPP = false;
#endif

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.System))
            {
                AddInfoBlock("System", new[]
                {
                    KInfoEntry.Field("Operating System", SystemInfo.operatingSystem),
                    KInfoEntry.Field("Device Name", SystemInfo.deviceName),
                    KInfoEntry.Field("Device Type", SystemInfo.deviceType),
                    KInfoEntry.Field("Device Model", SystemInfo.deviceModel),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Memory))
            {
                AddInfoBlock("Memory", new[]
                {
                    KInfoEntry.Field("System Memory", KSizeFormatter.FromMegabytes(SystemInfo.systemMemorySize)),
                    KInfoEntry.Space(),
                    KInfoEntry.Field("Reserved",
                        () => $"{(Profiler.GetTotalReservedMemoryLong() / 1048576D).ToString("0.00")} MB"),
                    KInfoEntry.Field("Allocated",
                        () => $"{(Profiler.GetTotalAllocatedMemoryLong() / 1048576D).ToString("0.00")} MB"),
                    KInfoEntry.Field("Mono", () => $"{(Profiler.GetMonoUsedSizeLong() / 1048576D).ToString("0.00")} MB"),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder, 0.5f);
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.CPU))
            {
                AddInfoBlock("CPU", new[]
                {
                    KInfoEntry.Field("CPU Type", SystemInfo.processorType),
                    KInfoEntry.Field("CPU Count", SystemInfo.processorCount),
                    KInfoEntry.Field("CPU Frequency", $"{SystemInfo.processorFrequency}MHz"),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.GPU))
            {
                AddInfoBlock("GPU", new[]
                {
                    KInfoEntry.Field("Device Name", SystemInfo.graphicsDeviceName),
                    KInfoEntry.Field("Device Vendor", SystemInfo.graphicsDeviceVendor),
                    KInfoEntry.Field("Device Version", SystemInfo.graphicsDeviceVersion),
                    KInfoEntry.Field("Graphics Memory", KSizeFormatter.FromMegabytes(SystemInfo.graphicsMemorySize)),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }

#if UNITY_STANDALONE
            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Storage))
            {
                var storageEntries = new List<KInfoEntry>();

                foreach (var drive in DriveInfo.GetDrives())
                {
                    storageEntries.Add(KInfoEntry.Label($"Drive {drive.VolumeLabel}"));

                    if (!drive.IsReady) continue;

                    storageEntries.Add(KInfoEntry.Field("  Drive Type", drive.DriveType));
                    storageEntries.Add(KInfoEntry.Field("  Total", KSizeFormatter.FromBytes(drive.TotalSize)));
                    storageEntries.Add(KInfoEntry.Field("  Free", KSizeFormatter.FromBytes(drive.TotalFreeSpace)));
                }

                AddInfoBlock("Storage", storageEntries, KSettings.Instance.TabSettings.System.DefaultSortOrder, 300f);
            }
#endif

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Battery))
            {
                if (SystemInfo.batteryStatus != BatteryStatus.Unknown)
                {
                    AddInfoBlock("Battery", new[]
                    {
                        KInfoEntry.Field("Status", () => SystemInfo.batteryStatus),
                        KInfoEntry.Field("Charge", () => $"{((byte) (SystemInfo.batteryLevel * 100)).ToString()}%"),
                    }, KSettings.Instance.TabSettings.System.DefaultSortOrder, 10f);
                }
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Display))
            {
                AddInfoBlock("Display", new[]
                {
                    KInfoEntry.Field("Resolution", () => $"{Screen.width}x{Screen.height}"),
                    KInfoEntry.Field("DPI", () => Screen.dpi),
                    KInfoEntry.Field("Fullscreen Mode", () => Screen.fullScreenMode),
                    KInfoEntry.Field("Fullscreen", () => Screen.fullScreen),
                    KInfoEntry.Field("Orientation", () => Screen.orientation),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder, 10f);
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Runtime))
            {
                AddInfoBlock("Runtime", new[]
                {
                    KInfoEntry.Field("Play Time", () => TimeSpan.FromSeconds(Time.unscaledTime).ToString("hh':'mm':'ss")),
                    KInfoEntry.Field("Level Play Time",
                        () => TimeSpan.FromSeconds(Time.timeSinceLevelLoad).ToString("hh':'mm':'ss")),
                    KInfoEntry.Field("Current Level", () =>
                    {
                        var scene = SceneManager.GetActiveScene();

                        return $"{scene.name} ({scene.buildIndex.ToString()})";
                    }),
                    KInfoEntry.Field("Quality Level", () =>
                    {
                        var quality = QualitySettings.GetQualityLevel();

                        return $"{QualitySettings.names[quality]} ({quality.ToString()})";
                    })
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder, 0.2f);
            }

#if UNITY_IOS
            if (KSettings.Instance.TabSettings.System.EnabledInfoBlocks.HasFlag(DefaultInfoBlocks.IOS))
            {
                AddInfoBlock("iOS", new[]
                {
                    KInfoEntry.Create("Generation", UnityEngine.iOS.Device.generation),
                    KInfoEntry.Create("Ad Tracking", UnityEngine.iOS.Device.advertisingTrackingEnabled),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }
#endif

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Unity))
            {
                AddInfoBlock("Unity", new[]
                {
                    KInfoEntry.Field("Install Mode", Application.installMode),
                    KInfoEntry.Field("Platform", Application.platform),
                    KInfoEntry.Field("System Language", Application.systemLanguage),
                    KInfoEntry.Field("Debug Build", Debug.isDebugBuild),
                    KInfoEntry.Field("Unity Pro", Application.HasProLicense()),
                    KInfoEntry.Field("IL2CPP", il2CPP),
                    KInfoEntry.Field("Sandbox", Application.sandboxType),
                    KInfoEntry.Field("Application Version", Application.version),
                    KInfoEntry.Field("Unity Version", Application.unityVersion),
                    KInfoEntry.Field("KDebugger Version", VersionInfo.Version),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.Features))
            {
                AddInfoBlock("Features", new[]
                {
                    KInfoEntry.Field("Audio", SystemInfo.supportsAudio),
                    KInfoEntry.Field("Accelerometer", SystemInfo.supportsAccelerometer),
                    KInfoEntry.Field("Location", SystemInfo.supportsLocationService),
                    KInfoEntry.Field("Gyroscope", SystemInfo.supportsGyroscope),
                    KInfoEntry.Field("Vibration", SystemInfo.supportsVibration),
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }

            if (KSettings.Instance.TabSettings.System.InfoBlocks.HasFlag(DefaultInfoBlocks.GraphicsFeatures))
            {
                AddInfoBlock("Graphics Features", new[]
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
                }, KSettings.Instance.TabSettings.System.DefaultSortOrder);
            }
        }

        private void SortBlocks()
        {
            var blocks = _blocks.Values.ToList();

            blocks.Sort((block1, block2) => block1.SortIndex.CompareTo(block2.SortIndex));

            for (var i = 0; i < _blocks.Count; i++)
            {
                blocks[i].transform.SetSiblingIndex(i);
            }
        }

        [Flags]
        public enum DefaultInfoBlocks : uint
        {
            None = 0,
            All = uint.MaxValue,
            System = 1,
            Memory = 1 << 1,
            CPU = 1 << 2,
            GPU = 1 << 3,
            Storage = 1 << 4,
            Battery = 1 << 5,
            Display = 1 << 6,
            Runtime = 1 << 8,
            IOS = 1 << 9,
            Unity = 1 << 10,
            Features = 1 << 11,
            GraphicsFeatures = 1 << 12,
        }
    }

    public static partial class KDebugExtension
    {
        public static KTabSystemControl System(this KDebug debug)
        {
            return debug.GetTabControl<KTabSystemControl>(KTabSystemControl.TabId);
        }
    }
}