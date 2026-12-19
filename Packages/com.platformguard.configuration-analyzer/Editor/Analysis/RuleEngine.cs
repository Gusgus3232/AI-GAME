using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard {
 internal static class RuleEngine {
  static readonly List<IValidationRule> Rules=new List<IValidationRule> {
   new MissingModuleRule(),new RequiredBackendRule(),new PlaceholderIdentifierRule(),new CaptureWarningRule()
  };
  internal static IReadOnlyList<IValidationRule> RegisteredRules { get { return Rules.AsReadOnly(); } }
  internal static List<ConfigurationFinding> Evaluate(ConfigurationSnapshot snapshot) {
   var findings=new List<ConfigurationFinding>();
   if(snapshot==null||snapshot.platforms==null) {
    findings.Add(new ConfigurationFinding { id="snapshot.invalid",title="Snapshot unavailable",message="No configuration snapshot was supplied.",severity=FindingSeverity.Error,confidence=FindingConfidence.High,recommendation="Run a new scan." });
    return findings;
   }
   foreach(var rule in Rules.Where(x=>x.IsEnabled)) {
    try { findings.AddRange(rule.Evaluate(snapshot)??Enumerable.Empty<ConfigurationFinding>()); }
    catch(System.Exception ex) {
     findings.Add(new ConfigurationFinding { id="rule.exception."+rule.Id, title="Validation rule failed",message=rule.Title+": "+ex.Message,severity=FindingSeverity.Warning,confidence=FindingConfidence.High,recommendation="Export diagnostics and report this rule failure." });
    }
   }
   return findings;
  }
 }
}