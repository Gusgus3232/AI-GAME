using System.Collections.Generic;
namespace PlatformGuard {
 public static class ConfigurationValidator {
  public static List<ConfigurationFinding> Validate(ConfigurationSnapshot snapshot) { return RuleEngine.Evaluate(snapshot); }
 }
}