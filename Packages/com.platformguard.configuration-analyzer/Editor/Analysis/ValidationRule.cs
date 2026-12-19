using System;
using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard {
 public interface IValidationRule {
  string Id { get; }
  string Title { get; }
  bool IsEnabled { get; }
  IEnumerable<ConfigurationFinding> Evaluate(ConfigurationSnapshot snapshot);
 }
 public abstract class ValidationRule : IValidationRule {
  public abstract string Id { get; }
  public abstract string Title { get; }
  public virtual bool IsEnabled { get { return true; } }
  public abstract IEnumerable<ConfigurationFinding> Evaluate(ConfigurationSnapshot snapshot);
  protected static ConfigurationFinding Finding(string id,string platform,string key,string title,string message,string recommendation,FindingSeverity severity,FindingConfidence confidence,string evidence) {
   return new ConfigurationFinding { id=id,platformId=platform,settingKey=key,title=title,message=message,recommendation=recommendation,severity=severity,confidence=confidence,evidence=evidence };
  }
 }
 public sealed class PlaceholderIdentifierRule : ValidationRule {
  public override string Id { get { return "identifier.placeholder"; } }
  public override string Title { get { return "Placeholder application identifier"; } }
  public override IEnumerable<ConfigurationFinding> Evaluate(ConfigurationSnapshot s) {
   foreach(var p in s.platforms??new List<PlatformConfiguration>()) {
    var v=p.settings?.FirstOrDefault(x=>x!=null&&x.key=="applicationIdentifier")?.value;
    if(!string.IsNullOrEmpty(v)&&(v.IndexOf("Company.Product",StringComparison.OrdinalIgnoreCase)>=0||v.IndexOf("com.Company",StringComparison.OrdinalIgnoreCase)>=0||v.IndexOf("DefaultCompany",StringComparison.OrdinalIgnoreCase)>=0))
     yield return Finding(Id,p.platformId,"applicationIdentifier",Title,"Identifier appears to contain a Unity template value: "+v,"Set a unique reverse-DNS identifier before publishing.",FindingSeverity.Warning,FindingConfidence.High,"applicationIdentifier = "+v);
   }
  }
 }
 public sealed class RequiredBackendRule : ValidationRule {
  public override string Id { get { return "backend.expected_il2cpp"; } }
  public override string Title { get { return "Unexpected scripting backend"; } }
  public override IEnumerable<ConfigurationFinding> Evaluate(ConfigurationSnapshot s) {
   foreach(var p in s.platforms??new List<PlatformConfiguration>()) {
    string module=p.settings?.FirstOrDefault(x=>x!=null&&x.key=="module")?.value;
    string backend=p.settings?.FirstOrDefault(x=>x!=null&&x.key=="scriptingBackend")?.value;
    if(module=="Unavailable"||string.IsNullOrEmpty(backend)) continue;
    if((p.platformId=="ios"||p.platformId=="webgl")&&!string.Equals(backend,"IL2CPP",StringComparison.OrdinalIgnoreCase))
     yield return Finding(Id,p.platformId,"scriptingBackend",Title,p.platformName+" is configured with "+backend+".","Review backend requirements for this target and Unity version. Confirm against Unity's current platform documentation before changing it.",FindingSeverity.Warning,FindingConfidence.Medium,"scriptingBackend = "+backend+"; platform = "+p.platformId);
   }
  }
 }
 public sealed class CaptureWarningRule : ValidationRule {
  public override string Id { get { return "capture.warning"; } }
  public override string Title { get { return "Setting could not be read"; } }
  public override IEnumerable<ConfigurationFinding> Evaluate(ConfigurationSnapshot s) {
   foreach(var p in s.platforms??new List<PlatformConfiguration>())
    foreach(string w in p.captureWarnings??new List<string>())
     yield return Finding(Id,p.platformId,"",Title,w,"Check this setting manually. PlatformGuard does not modify project settings.",FindingSeverity.Warning,FindingConfidence.High,"Capture exception: "+w);
  }
 }
 public sealed class MissingModuleRule : ValidationRule {
  public override string Id { get { return "module.missing"; } }
  public override string Title { get { return "Build module unavailable"; } }
  public override IEnumerable<ConfigurationFinding> Evaluate(ConfigurationSnapshot s) {
   foreach(var p in s.platforms??new List<PlatformConfiguration>()) {
    var module=p.settings?.FirstOrDefault(x=>x!=null&&x.key=="module");
    if(module!=null&&module.value=="Unavailable")
     yield return Finding(Id,p.platformId,"module",Title,p.platformName+" build support is not installed. Platform-specific settings were not inspected.","Install the matching Build Support module if you intend to build for this platform.",FindingSeverity.Info,FindingConfidence.High,"module = Unavailable");
   }
  }
 }
}