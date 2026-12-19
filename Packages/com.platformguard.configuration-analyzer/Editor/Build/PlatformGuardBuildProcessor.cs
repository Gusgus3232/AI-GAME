using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace PlatformGuard {
 internal sealed class PlatformGuardBuildProcessor : IPreprocessBuildWithReport {
  public int callbackOrder { get { return 0; } }
  public void OnPreprocessBuild(BuildReport report) {
   try {
    var snapshot=ConfigurationScanner.Scan();
    var p=snapshot.platforms.FirstOrDefault(x=>Matches(x.platformId,report.summary.platform));
    if(p==null) { Debug.LogWarning("[PlatformGuard] No configuration profile matched build target "+report.summary.platform+"."); return; }
    var current=new AnalysisResult { snapshot=new ConfigurationSnapshot { projectName=snapshot.projectName,unityVersion=snapshot.unityVersion,platforms=new System.Collections.Generic.List<PlatformConfiguration>{p} },findings=ConfigurationValidator.Validate(new ConfigurationSnapshot { projectName=snapshot.projectName,unityVersion=snapshot.unityVersion,platforms=new System.Collections.Generic.List<PlatformConfiguration>{p} }) };
    foreach(var f in current.findings) {
     string message="[PlatformGuard] "+f.severity+" "+f.title+": "+f.message+" Evidence: "+f.evidence+" Recommendation: "+f.recommendation;
     if(f.severity==FindingSeverity.Error) Debug.LogError(message); else if(f.severity==FindingSeverity.Warning) Debug.LogWarning(message); else Debug.Log(message);
    }
    var baseline=SnapshotHistory.LoadLatest();
    if(baseline!=null) {
     var baselineResult=new AnalysisResult { snapshot=baseline,findings=ConfigurationValidator.Validate(baseline) };
     var regression=RegressionAnalyzer.Compare(current,baselineResult);
     if(regression.newFindings>0) Debug.LogWarning("[PlatformGuard] Build target has "+regression.newFindings+" new advisory finding(s) compared with the latest local snapshot.");
    }
    SnapshotHistory.Save(snapshot);
    Debug.Log("[PlatformGuard] Pre-build analysis complete. Findings are advisory; build blocking is disabled.");
   } catch(Exception ex) { Debug.LogWarning("[PlatformGuard] Pre-build analysis could not complete: "+ex.Message); }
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