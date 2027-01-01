// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;

namespace AccessibilityInsights.SharedUx.Utilities
{
    /// <summary>
    /// Launches external URLs via the shell only when they are absolute http/https URLs.
    /// URLs may originate from untrusted sources (e.g. loaded .a11ytest files), so any
    /// other scheme (file, UNC paths, custom protocol handlers, executables) is rejected.
    /// </summary>
    public static class SafeUrlLauncher
    {
        public static bool TryGetWebUri(string url, out Uri uri)
        {
            if (!string.IsNullOrWhiteSpace(url)
                && Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri candidate)
                && (candidate.Scheme == Uri.UriSchemeHttp || candidate.Scheme == Uri.UriSchemeHttps))
            {
                uri = candidate;
                return true;
            }

            uri = null;
            return false;
        }

        /// <summary>
        /// Opens the URL in the default browser if it is an absolute http/https URL.
        /// </summary>
        /// <returns>true if the URL was launched, false if it was rejected</returns>
        public static bool TryLaunch(string url)
        {
            if (!TryGetWebUri(url, out Uri uri))
            {
                return false;
            }

            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
            return true;
        }

        public static bool TryLaunch(Uri uri) => TryLaunch(uri?.OriginalString);
    }
}
