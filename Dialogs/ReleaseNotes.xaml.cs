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
using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace Micasa
{
    /// <summary>
    /// Fetch the contents of the Release_Notes.rtf file and display them in 
    /// ReleaseNotes.xaml.
    /// </summary>
    public partial class ReleaseNotes : Window
    {
        public ReleaseNotes()
        {
            string releaseNotesStr;
            string releaseNotesStrFlPath = @"Properties" + System.IO.Path.DirectorySeparatorChar + @"Release_Notes.rtf";

            InitializeComponent();
            try
            {
                releaseNotesStr = File.ReadAllText(releaseNotesStrFlPath);
            }
            catch (Exception e)
            {
                releaseNotesStr = @"Unexpected error (" + e.Message + @") reading Release Notes string from Properties file,\par{\tab{" + releaseNotesStrFlPath + @"}}";
            }
            rtbReleaseNotesText.SetRtf(releaseNotesStr);
        }

        /// <summary>
        /// Codebehind in support of the PreviewKeyDown event for the window.
        /// </summary>
        /// <remarks>
        /// When the Space key is pressed, it scrolls the Release Notes text down one page and marks 
        /// the event as handled.
        /// </remarks>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data for the KeyDown event.</param>
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            rtbReleaseNotesText.HandlePreviewKeys(sender, e);
        }

        private void OK_Click(object sender, RoutedEventArgs e) => Close();
    }
}
