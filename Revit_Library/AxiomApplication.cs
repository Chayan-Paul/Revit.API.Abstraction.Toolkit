using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library
{
    public class AxiomApplication : IAxiomApplication
    {
        private readonly UIApplication RevitUIApplication;

        public AxiomApplication(UIApplication revitApplication)
        {
            RevitUIApplication = revitApplication;
        }
        internal UIApplication NativeObj => RevitUIApplication;
        public string VersionName => RevitUIApplication.Application.VersionName;

        public string ApplicationVersion => RevitUIApplication.Application.VersionName.Substring(0, VersionName.IndexOf(' '));

        public IAxiomDocument GetActiveDocument()
        {
            UIDocument uIDocument = RevitUIApplication.ActiveUIDocument;
            if (uIDocument == null)
                throw new InvalidOperationException("No active document.");
            return new AxiomDocument(this, uIDocument.Document);
        }

        public IAxiomDocument OpenDocument(string documentPath)
        {
            return new AxiomDocument(this, RevitUIApplication.OpenAndActivateDocument(documentPath).Document);
        }
    }
}
