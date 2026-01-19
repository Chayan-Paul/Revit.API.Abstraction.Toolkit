
using Revit_Library.AxiomElement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomView
{
    internal class AxiomPlanView : IAxiomPlanView
    {
        private readonly Autodesk.Revit.DB.ViewPlan RevitPlanView;

        internal IAxiomDocument AxiomDocument;

        internal AxiomPlanView(IAxiomDocument axiomDocument, Autodesk.Revit.DB.ViewPlan viewPlan)
        {
            AxiomDocument = axiomDocument;
            RevitPlanView = viewPlan;
        }
        public int Id => RevitPlanView.Id.IntegerValue;

        public string ViewName => RevitPlanView.Name;

        public IAxiomDocument ParentDocument => AxiomDocument;

        public List<IAxiomElement> GetAllElementsInView()
        {
            var document = RevitPlanView.Document;
            if (document == null)
                return new List<IAxiomElement>();
            var elements = new Autodesk.Revit.DB.FilteredElementCollector(document, RevitPlanView.Id)
                 .WhereElementIsNotElementType()
                 .ToElements();

            List<IAxiomElement> axiomElements = new List<IAxiomElement>();
            foreach (var element in elements)
            {
                if (element != null && element.IsValidObject)
                    axiomElements.Add(new AxiomElement.AxiomElement(AxiomDocument, element));
            }
            return axiomElements;
        }

        public IAxiomElement GetElementInView(int elementId)
        {
            var document = RevitPlanView.Document;
            if (document == null)
                return null;

            Autodesk.Revit.DB.Element? element = new Autodesk.Revit.DB.FilteredElementCollector(document, RevitPlanView.Id)
                 .WhereElementIsNotElementType()
                 .FirstOrDefault(e => e.Id.IntegerValue == elementId);

            if (element != null && element.IsValidObject)
                return new AxiomElement.AxiomElement(AxiomDocument, element);
            else
                return null;
        }
    }
}
