using System.Reflection;
using ClassIsland.Shared;

namespace IslandCaller.Plugin2.Helpers;

/// <summary>
/// OmniTTS 桥接：OmniTTS.Shared 接口包只提供 net10.0 资产，net8.0 插件无法静态引用，
/// 因此在运行时按程序集名反射定位 OmniTTS 的 IOmniTTS 服务。
/// 未安装 OmniTTS 插件或程序集版本不匹配时保持为 null，调用方自动回退到其他 TTS 提供方。
/// </summary>
internal static class OmniTtsBridge
{
    private const string InterfaceAssemblyName = "OmniTTS.Shared";
    private const string InterfaceTypeName = "OmniTTS.Shared.IOmniTTS";

    private static object? _service;

    /// <summary>OmniTTS 服务是否可用。</summary>
    internal static bool IsAvailable => _service is not null;

    /// <summary>刷新 OmniTTS 服务引用，在插件初始化时调用。</summary>
    internal static void Refresh()
    {
        _service = null;
        try
        {
            var interfaceType = FindInterfaceType();
            if (interfaceType is null)
            {
                return;
            }

            _service = IAppHost.Host?.Services.GetService(interfaceType);
        }
        catch
        {
            _service = null;
        }
    }

    private static Type? FindInterfaceType()
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == InterfaceAssemblyName)
            ?? Assembly.Load(InterfaceAssemblyName);
        return assembly.GetType(InterfaceTypeName, throwOnError: false);
    }

    /// <summary>反射调用 IOmniTTS.PlayAudio(string, CancellationToken)。</summary>
    internal static void PlayAudio(string text, CancellationToken token)
    {
        if (_service is null)
        {
            return;
        }

        try
        {
            _service.GetType()
                .GetMethod("PlayAudio", [typeof(string), typeof(CancellationToken)])
                ?.Invoke(_service, [text, token]);
        }
        catch
        {
            // 播报失败不影响点名流程。
        }
    }
}
