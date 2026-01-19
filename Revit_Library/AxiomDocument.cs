using Autodesk.Revit.DB;
using Revit_Library.AxiomElement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library
{
    internal class AxiomDocument : IAxiomDocument
    {
        private readonly Document RevitDocument;
        private readonly IAxiomApplication Application;
        internal AxiomDocument(IAxiomApplication axiomApplication, Document revitDocument)
        {
            Application = axiomApplication;
            RevitDocument = revitDocument;
        }
        public Document NativeObj => RevitDocument;
        public IAxiomApplication Parent => Application;
        public string DocumentName => RevitDocument.Title;
        public string DocumentPath => RevitDocument.PathName;

        public void CloseDocument(bool IsSave)
        {
            if (RevitDocument.IsModified)
                RevitDocument.Close(IsSave);
        }

        public IAxiomElement GetElementFromDocument(int elementId)
        {
            Element revitElement = RevitDocument.GetElement(new ElementId(elementId));
            if (revitElement != null && revitElement.IsValidObject)
                return new AxiomElement.AxiomElement(this, revitElement);
            else
                return null;
        }
    }
}
