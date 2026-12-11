#region Copyright
// Micasa -- Your Photo Home -- A lightweight photo organiser & editor.
// Author: Christopher Rath <christopher@rath.ca>
// Archived at: http://rath.ca/
// Copyright 2021-2026 © Christopher Rath
// Distributed under the GNU Lesser General Public License v2.1
//     (see the About–→Terms menu item for the license text).
// Warranty: None, see the license.
#endregion
using RichTextBoxExtensions;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace Micasa
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Terms : Window
    {
        public Terms()
        {
            string licenseStr;
            string termsStrFlPath = @"Properties" + System.IO.Path.DirectorySeparatorChar + @"GNU_LGPL.rtf";

            InitializeComponent();

            try
            {
                licenseStr = File.ReadAllText(termsStrFlPath);
            }
            catch
            {
                licenseStr = @"Unexpected error reading License string from '" + termsStrFlPath + "'.";
            }

            licenseStr = licenseStr.Replace(Constants.sVersionToRepl, Constants.sMcVersion);
            licenseStr = licenseStr.Replace(Constants.sPlatformToRepl, Constants.sMcPlatform);
            rtbLicense.SetRtf(licenseStr.Replace(Constants.sCopyrightToRepl, Constants.sMcCopyright));
        }

        /// <summary>
        /// Codebehind in support of the PreviewKeyDown event for the window.
        /// </summary>
        /// <remarks>
        /// When the Space key is pressed, it scrolls the License text down one page and marks 
        /// the event as handled.
        /// </remarks>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data for the KeyDown event.</param>
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
                rtbLicense.HandlePreviewKeys(sender, e);
        }

        private void OK_Click(object sender, RoutedEventArgs e) => Close();
    }
}
