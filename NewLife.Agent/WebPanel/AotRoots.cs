#if !NET40
using System.Runtime.CompilerServices;

#if NET5_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif
using NewLife.Agent.WebPanel.Models;

namespace NewLife.Agent.WebPanel;

/// <summary>NativeAOT 元数据保留根。保证面板响应 DTO 与全局配置模型的公开成员在裁剪后仍可被反射枚举</summary>
/// <remarks>
/// 链接器不会因为源生成器（JsonMemberRegistrar）的静态 lambda 引用而保留"属性可枚举性"，
/// 必须以 DynamicDependency 显式声明；特性需挂在必然被执行的方法上（实测：静态构造器无效，被调用的 NoInlining 方法有效）。
/// 由 AgentWebPanel 构造函数调用 Ensure() 触发。新增响应 DTO 必须同步登记（UnitTest 有漂移防护测试）。
/// 全局配置（NewLife.Setting）与网络配置（NewLife.Net.SocketSetting）同样只在 Core 的配置绑定里被反射访问，
/// AOT 下缺此根会丢失全部成员：保存 Core.config/Socket.config 写不出任何节点，语言切换既不持久化，
/// 遇到已有空配置节还会抛 XmlWriter 异常。
/// </remarks>
public static class AotRoots
{
#if NET5_0_OR_GREATER
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof(NewLife.Setting))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof(NewLife.Net.SocketSetting))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ApiResult))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ApiResult<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(FreeMemoryResult))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LoginData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(SetupData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ConfigUpdateData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ConfigUpdateResult))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(StatusData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(FreeMemoryData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ConfigItem))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ConfigMetadataData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LogContentData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LogFileItem))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LogFilesData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(WatchServiceItem))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(WatchDogData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(HealthData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(GcCollectionsData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ExtensionsData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LanguageItem))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LanguagesData))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(PanelExtension))]
#endif
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void Ensure() { }

    /// <summary>反射探测被保留的元数据数量，供 AOT 冒烟断言语义</summary>
    /// <remarks>
    /// JIT 下反射一定成功，只有裁剪后的真实运行才能暴露漏登记；
    /// 返回摘要行，任意一项为 0 说明对应 DynamicDependency 或 JsonSerializable 登记失效。
    /// </remarks>
    /// <returns>摘要行；未启用裁剪的旧目标返回 null</returns>
    public static String DumpReflection()
    {
#if NET5_0_OR_GREATER
        var setting = typeof(NewLife.Setting).GetProperties().Length;
        var socket = typeof(NewLife.Net.SocketSetting).GetProperties().Length;
        var apiResult = typeof(ApiResult).GetProperties().Length;
        var status = typeof(StatusData).GetProperties().Length;
        var generic = typeof(ApiResult<>).GetProperties().Length;

        return $"AOT_REFLECT_ROOTS=setting:{setting},socket:{socket},apiresult:{apiResult},status:{status},generic:{generic}";
#else
        return null;
#endif
    }
}
#endif
