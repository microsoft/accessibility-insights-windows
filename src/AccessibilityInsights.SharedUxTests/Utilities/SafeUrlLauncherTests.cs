// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using AccessibilityInsights.SharedUx.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AccessibilityInsights.SharedUxTests.Utilities
{
    [TestClass]
    public class SafeUrlLauncherTests
    {
        [DataTestMethod]
        [DataRow("https://accessibilityinsights.io/docs")]
        [DataRow("http://example.com/path?q=1")]
        [DataRow("  https://example.com  ")]
        public void TryGetWebUri_HttpOrHttps_ReturnsTrue(string url)
        {
            Assert.IsTrue(SafeUrlLauncher.TryGetWebUri(url, out var uri));
            Assert.IsNotNull(uri);
        }

        [DataTestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("calc.exe")]
        [DataRow(@"C:\Windows\System32\calc.exe")]
        [DataRow(@"\\attacker\share\payload.exe")]
        [DataRow("file:///C:/Windows/System32/calc.exe")]
        [DataRow("ms-settings:privacy")]
        [DataRow("search-ms:query=x")]
        [DataRow("javascript:alert(1)")]
        [DataRow("ftp://example.com/file")]
        public void TryGetWebUri_NonWebTarget_ReturnsFalse(string url)
        {
            Assert.IsFalse(SafeUrlLauncher.TryGetWebUri(url, out var uri));
            Assert.IsNull(uri);
        }

        [TestMethod]
        public void TryLaunch_NonWebTarget_ReturnsFalseWithoutLaunching()
        {
            Assert.IsFalse(SafeUrlLauncher.TryLaunch(@"\\attacker\share\payload.exe"));
            Assert.IsFalse(SafeUrlLauncher.TryLaunch((System.Uri)null));
        }
    }
}
