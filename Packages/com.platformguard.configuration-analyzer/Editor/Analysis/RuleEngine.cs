using System;
using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard {
 public static class PlatformGuardRules {
  static readonly List<IValidationRule> Rules=new List<IValidationRule> { new MissingModuleRule(),new RequiredBackendRule(),new PlaceholderIdentifierRule(),new CaptureWarningRule() };
  public static IReadOnlyList<IValidationRule> RegisteredRules { get { return Rules.AsReadOnly(); } }
  public static void Register(IValidationRule rule) {
   if(rule==null) throw new ArgumentNullException(nameof(rule));
   if(string.IsNullOrEmpty(rule.Id)) throw new ArgumentException("A rule must have a stable, non-empty ID.",nameof(rule));
   if(Rules.Any(x=>string.Equals(x.Id,rule.Id,StringComparison.Ordinal))) throw new InvalidOperationException("A rule with ID '"+rule.Id+"' is already registered.");
   Rules.Add(rule);
  }
  public static bool Unregister(string id) {
   var rule=Rules.FirstOrDefault(x=>string.Equals(x.Id,id,StringComparison.Ordinal));
   return rule!=null&&Rules.Remove(rule);
  }
 }
 internal static class RuleEngine {
  internal static List<ConfigurationFinding> Evaluate(ConfigurationSnapshot snapshot) {
   var findings=new List<ConfigurationFinding>();
   if(snapshot==null||snapshot.platforms==null) {
    findings.Add(new ConfigurationFinding { id="snapshot.invalid",title="Snapshot unavailable",message="No configuration snapshot was supplied.",severity=FindingSeverity.Error,confidence=FindingConfidence.High,recommendation="Run a new scan." });
    return findings;
   }
   foreach(var rule in PlatformGuardRules.RegisteredRules.Where(x=>x.IsEnabled).ToArray()) {
    try { findings.AddRange(rule.Evaluate(snapshot)??Enumerable.Empty<ConfigurationFinding>()); }
    catch(Exception ex) {
     findings.Add(new ConfigurationFinding { id="rule.exception."+rule.Id,title="Validation rule failed",message=rule.Title+": "+ex.Message,severity=FindingSeverity.Warning,confidence=FindingConfidence.High,recommendation="Export diagnostics and report this rule failure." });
    }
   }
   return findings;
  }
 }
}