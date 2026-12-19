using NUnit.Framework;
using PlatformGuard;
using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard.Tests {
 public class ConfigurationValidatorTests {
  [Test] public void NullSnapshot_ReturnsError() {
   var f=ConfigurationValidator.Validate(null);
   Assert.That(f,Has.Count.EqualTo(1));
   Assert.That(f[0].severity,Is.EqualTo(FindingSeverity.Error));
  }
  [Test] public void IosMonoBackend_IsReportedWithEvidenceAndConfidence() {
   var s=Snapshot("ios","Installed",new SettingValue { key="scriptingBackend",value="Mono" });
   var f=ConfigurationValidator.Validate(s).First(x=>x.id=="backend.expected_il2cpp");
   Assert.That(f.severity,Is.EqualTo(FindingSeverity.Warning));
   Assert.That(f.confidence,Is.EqualTo(FindingConfidence.Medium));
   Assert.That(f.evidence,Does.Contain("Mono"));
  }
  [Test] public void MissingModule_SkipsBackendRule() {
   var s=Snapshot("webgl","Unavailable",new SettingValue { key="scriptingBackend",value="Mono" });
   Assert.That(ConfigurationValidator.Validate(s).Exists(x=>x.id=="backend.expected_il2cpp"),Is.False);
  }
  [Test] public void PlaceholderIdentifier_IsReported() {
   var s=Snapshot("android","Installed",new SettingValue { key="applicationIdentifier",value="com.Company.Product" });
   Assert.That(ConfigurationValidator.Validate(s).Exists(x=>x.id=="identifier.placeholder"),Is.True);
  }
  [Test] public void HealthSummary_ReflectsWarnings() {
   var s=Snapshot("android","Installed");
   var r=new AnalysisResult { snapshot=s,findings=new List<ConfigurationFinding> { new ConfigurationFinding { platformId="android",severity=FindingSeverity.Warning } } };
   var h=HealthAnalyzer.Calculate(r);
   Assert.That(h.status,Is.EqualTo(ProjectHealthStatus.Attention));
   Assert.That(h.score,Is.EqualTo(88));
  }
  [Test] public void UnavailablePlatformsAreNotScoredOrCountedInCoverage() {
   var s=new ConfigurationSnapshot { platforms=new List<PlatformConfiguration> {
    new PlatformConfiguration { platformId="windows",settings=new List<SettingValue>{new SettingValue { key="module",value="Installed" }} },
    new PlatformConfiguration { platformId="ios",settings=new List<SettingValue>{new SettingValue { key="module",value="Unavailable" }} },
    new PlatformConfiguration { platformId="android",settings=new List<SettingValue>() }
   }};
   var h=HealthAnalyzer.Calculate(new AnalysisResult { snapshot=s,findings=new List<ConfigurationFinding>{new ConfigurationFinding { platformId="ios",severity=FindingSeverity.Info }} });
   Assert.That(h.score,Is.EqualTo(100));
   Assert.That(h.status,Is.EqualTo(ProjectHealthStatus.Healthy));
   Assert.That(h.inspectedPlatforms,Is.EqualTo(1));
   Assert.That(h.totalPlatforms,Is.EqualTo(3));
   Assert.That(h.coveragePercent,Is.EqualTo(33));
   Assert.That(h.platforms.Single(x=>x.platformId=="ios").status,Is.EqualTo(ProjectHealthStatus.NotInspected));
   Assert.That(h.platforms.Single(x=>x.platformId=="ios").score,Is.EqualTo(-1));
  }
  [Test] public void NoInspectedPlatformsProducesUnknownHealth() {
   var s=Snapshot("ios","Unavailable");
   var h=HealthAnalyzer.Calculate(new AnalysisResult { snapshot=s });
   Assert.That(h.status,Is.EqualTo(ProjectHealthStatus.Unknown));
   Assert.That(h.score,Is.EqualTo(0));
   Assert.That(h.inspectedPlatforms,Is.EqualTo(0));
  }
  [Test] public void InformationalFindingsDoNotReduceHealthScore() {
   var s=Snapshot("android","Installed");
   var r=new AnalysisResult { snapshot=s,findings=new List<ConfigurationFinding> { new ConfigurationFinding { platformId="android",severity=FindingSeverity.Info } } };
   var h=HealthAnalyzer.Calculate(r);
   Assert.That(h.score,Is.EqualTo(100));
   Assert.That(h.status,Is.EqualTo(ProjectHealthStatus.Healthy));
  }
  [Test] public void RegressionComparison_DetectsIntroducedAndResolved() {
   var oldFinding=new ConfigurationFinding { id="old",platformId="android",settingKey="x",message="old" };
   var newFinding=new ConfigurationFinding { id="new",platformId="android",settingKey="y",message="new" };
   var oldResult=new AnalysisResult { findings=new List<ConfigurationFinding>{oldFinding} };
   var current=new AnalysisResult { findings=new List<ConfigurationFinding>{newFinding} };
   var diff=RegressionAnalyzer.Compare(current,oldResult);
   Assert.That(diff.newFindings,Is.EqualTo(1));
   Assert.That(diff.resolvedFindings,Is.EqualTo(1));
  }
  [Test] public void RegressionComparison_HandlesDuplicateFindingKeys() {
   var a=new ConfigurationFinding { id="capture.warning",platformId="android",message="one" };
   var b=new ConfigurationFinding { id="capture.warning",platformId="android",message="two" };
   Assert.DoesNotThrow(()=>RegressionAnalyzer.Compare(new AnalysisResult { findings=new List<ConfigurationFinding>{a,b} },new AnalysisResult()));
  }
  static ConfigurationSnapshot Snapshot(string id,string module,params SettingValue[] extra) {
   var settings=new List<SettingValue> { new SettingValue { key="module",value=module } };
   settings.AddRange(extra);
   return new ConfigurationSnapshot { platforms=new List<PlatformConfiguration> { new PlatformConfiguration { platformId=id,platformName=id,settings=settings } } };
  }
 }
}