using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library
{
    /// <summary>
    /// Provides an abstraction over the native Revit UIApplication
    /// for application-level operations and document management.
    /// </summary>
    public class AxiomApplication : IAxiomApplication
    {
        private readonly UIApplication RevitUIApplication;

        /// <summary>
        /// Initializes the application wrapper using the native
        /// Revit UIApplication instance.
        /// </summary>
        public AxiomApplication(UIApplication revitApplication)
        {
            RevitUIApplication = revitApplication;
        }

        /// <summary>
        /// Gets the underlying native Revit UIApplication instance.
        /// </summary>
        internal UIApplication NativeObj => RevitUIApplication;

        /// <summary>
        /// Gets the full version name of the Revit application.
        /// </summary>
        public string VersionName => RevitUIApplication.Application.VersionName;


        /// <summary>
        /// Gets the first portion of the Revit application version name.
        /// </summary>
        public string VersionNumber => RevitUIApplication.Application.VersionNumber.Substring(0, VersionName.IndexOf(' '));


        /// <summary>
        /// Retrieves the currently active Revit document
        /// as an IAxiomDocument instance.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when no active document is available.
        /// </exception>
        public IAxiomDocument GetActiveDocument()
        {
            UIDocument uIDocument = RevitUIApplication.ActiveUIDocument;
            if (uIDocument == null)
                throw new InvalidOperationException("No active document.");
            return new AxiomDocument(this, uIDocument.Document);
        }

        /// <summary>
        /// Opens and activates a Revit document from the specified
        /// file path and returns it as an IAxiomDocument instance.
        /// </summary>
        /// <param name="documentPath">The document file path.</param>
        public IAxiomDocument OpenDocument(string documentPath)
        {
            return new AxiomDocument(this, RevitUIApplication.OpenAndActivateDocument(documentPath).Document);
        }
    }
}
