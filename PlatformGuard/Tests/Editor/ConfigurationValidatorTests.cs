using NUnit.Framework;
using PlatformGuard;
using System.Collections.Generic;
namespace PlatformGuard.Tests {
 public class ConfigurationValidatorTests {
  [Test] public void NullSnapshot_ReturnsError() { var f=ConfigurationValidator.Validate(null); Assert.That(f,Has.Count.EqualTo(1)); Assert.That(f[0].severity,Is.EqualTo(FindingSeverity.Error)); }
  [Test] public void IosMonoBackend_IsReported() {
   var s=new ConfigurationSnapshot { platforms=new List<PlatformConfiguration> { new PlatformConfiguration { platformId="ios",platformName="iOS",settings=new List<SettingValue> { new SettingValue { key="module",value="Installed" },new SettingValue { key="scriptingBackend",value="Mono" } } } } };
   Assert.That(ConfigurationValidator.Validate(s).Exists(x=>x.id=="backend.expected_il2cpp"),Is.True);
  }
  [Test] public void MissingModule_SkipsBackendRule() {
   var s=new ConfigurationSnapshot { platforms=new List<PlatformConfiguration> { new PlatformConfiguration { platformId="webgl",platformName="WebGL",settings=new List<SettingValue> { new SettingValue { key="module",value="Unavailable" } } } } };
   Assert.That(ConfigurationValidator.Validate(s).Exists(x=>x.id=="backend.expected_il2cpp"),Is.False);
  }
 }
}