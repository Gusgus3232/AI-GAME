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
    var targetSnapshot=new ConfigurationSnapshot { projectName=snapshot.projectName,unityVersion=snapshot.unityVersion,platforms=new System.Collections.Generic.List<PlatformConfiguration>{p} };
    var current=new AnalysisResult { snapshot=targetSnapshot,findings=ConfigurationValidator.Validate(targetSnapshot) };
    foreach(var f in current.findings) {
     string message="[PlatformGuard] "+f.severity+" "+f.title+": "+f.message+" Evidence: "+f.evidence+" Recommendation: "+f.recommendation;
     if(f.severity==FindingSeverity.Error) Debug.LogError(message); else if(f.severity==FindingSeverity.Warning) Debug.LogWarning(message); else Debug.Log(message);
    }
    var baseline=SnapshotHistory.LoadLatest();
    var baselinePlatform=baseline?.platforms?.FirstOrDefault(x=>x.platformId==p.platformId);
    if(baselinePlatform!=null) {
     var baselineSnapshot=new ConfigurationSnapshot { projectName=baseline.projectName,unityVersion=baseline.unityVersion,platforms=new System.Collections.Generic.List<PlatformConfiguration>{baselinePlatform} };
     var baselineResult=new AnalysisResult { snapshot=baselineSnapshot,findings=ConfigurationValidator.Validate(baselineSnapshot) };
     var regression=RegressionAnalyzer.Compare(current,baselineResult);
     Debug.Log("[PlatformGuard] Target baseline comparison: "+regression.newFindings+" new, "+regression.resolvedFindings+" resolved findings.");
     foreach(var f in regression.introduced) Debug.LogWarning("[PlatformGuard] New finding: "+f.title+" — "+f.message);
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