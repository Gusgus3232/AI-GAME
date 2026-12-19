using System.Collections.Generic;
using UnityEditor;
namespace PlatformGuard {
 internal static class PlatformCatalog {
  internal static List<PlatformConfigurationTarget> Get() { return new List<PlatformConfigurationTarget> {
   new PlatformConfigurationTarget("windows","Windows (64-bit)",BuildTarget.StandaloneWindows64,BuildTargetGroup.Standalone),
   new PlatformConfigurationTarget("macos","macOS",BuildTarget.StandaloneOSX,BuildTargetGroup.Standalone),
   new PlatformConfigurationTarget("android","Android",BuildTarget.Android,BuildTargetGroup.Android),
   new PlatformConfigurationTarget("ios","iOS",BuildTarget.iOS,BuildTargetGroup.iOS),
   new PlatformConfigurationTarget("webgl","WebGL",BuildTarget.WebGL,BuildTargetGroup.WebGL)
  }; }
 }
 internal sealed class PlatformConfigurationTarget {
  internal readonly string Id,Name; internal readonly BuildTarget Target; internal readonly BuildTargetGroup Group;
  internal bool Supported; internal string SupportMessage;
  internal PlatformConfigurationTarget(string id,string name,BuildTarget target,BuildTargetGroup group) {
   Id=id; Name=name; Target=target; Group=group;
   try { Supported=BuildPipeline.IsBuildTargetSupported(group,target); SupportMessage=Supported?"Build module installed.":"Build module unavailable."; }
   catch(System.Exception ex) { SupportMessage="Availability check failed: "+ex.Message; }
  }
 }
}