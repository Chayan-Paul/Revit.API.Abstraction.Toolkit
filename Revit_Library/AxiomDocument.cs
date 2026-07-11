using Autodesk.Revit.DB;
using Revit_Library.AxiomElement;
using Revit_Library.AxiomView;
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
        internal Document NativeObj => RevitDocument;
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

        internal IAxiomPlanView GetPlanViewByName(string viewName) 
        {
            ViewPlan planView = new FilteredElementCollector(RevitDocument)
                .OfClass(typeof(ViewPlan))
                .Cast<ViewPlan>()
                .FirstOrDefault(v => v.Name.Equals(viewName, StringComparison.OrdinalIgnoreCase));

            return new AxiomPlanView(this, planView);
        }
    }
}
