using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace PlatformGuard {
 internal sealed class PlatformGuardBuildProcessor : IPreprocessBuildWithReport {
  public int callbackOrder { get { return 0; } }
  public void OnPreprocessBuild(BuildReport report) {
   var snapshot=ConfigurationScanner.Scan();
   var p=snapshot.platforms.FirstOrDefault(x=>Matches(x.platformId,report.summary.platform));
   if(p==null) return;
   var findings=ConfigurationValidator.Validate(new ConfigurationSnapshot { projectName=snapshot.projectName,unityVersion=snapshot.unityVersion,platforms=new System.Collections.Generic.List<PlatformConfiguration>{p} });
   foreach(var f in findings) {
    string message="[PlatformGuard] "+f.title+": "+f.message+" Recommendation: "+f.recommendation;
    if(f.severity==FindingSeverity.Error) Debug.LogError(message); else if(f.severity==FindingSeverity.Warning) Debug.LogWarning(message); else Debug.Log(message);
   }
  }
  static bool Matches(string id,BuildTarget target) {
   switch(id) {
    case "windows": return target==BuildTarget.StandaloneWindows||target==BuildTarget.StandaloneWindows64;
    case "macos": return target==BuildTarget.StandaloneOSX;
    case "android": return target==BuildTarget.Android;
    case "ios": return target==BuildTarget.iOS;
    case "webgl": return target==BuildTarget.WebGL;
    default: return false;
   }
  }
 }
}