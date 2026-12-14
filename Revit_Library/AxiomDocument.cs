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
    /// <summary>
    /// Provides an abstraction over the native Revit Document
    /// for document management, element retrieval, and view access.
    /// </summary>
    internal class AxiomDocument : IAxiomDocument
    {
        private readonly Document RevitDocument;
        private readonly IAxiomApplication Application;

        /// <summary>
        /// Initializes the document wrapper using the parent Axiom
        /// application and native Revit document.
        /// </summary>
        /// <param name="axiomApplication">The parent application instance.</param>
        /// <param name="revitDocument">The native Revit document.</param>
        internal AxiomDocument(IAxiomApplication axiomApplication, Document revitDocument)
        {
            Application = axiomApplication;
            RevitDocument = revitDocument;
        }

        /// <summary>
        /// Gets the underlying native Revit Document instance.
        /// </summary>
        internal Document NativeObj => RevitDocument;

        /// <summary>
        /// Gets the parent Axiom application associated with the document.
        /// </summary>
        public IAxiomApplication Parent => Application;

        /// <summary>
        /// Gets the title of the Revit document.
        /// </summary>
        public string DocumentName => RevitDocument.Title;

        /// <summary>
        /// Gets the file path of the Revit document.
        /// </summary>
        public string DocumentPath => RevitDocument.PathName;

        /// <summary>
        /// Wraps the active Revit view as an Axiom plan view.
        /// </summary>
        public IAxiomPlanView ActiveView => new AxiomPlanView(this, RevitDocument.ActiveView as ViewPlan);

        /// <summary>
        /// Closes the document if it has been modified, with an
        /// option to save the changes.
        /// </summary>
        /// <param name="IsSave">Indicates whether changes should be saved.</param>
        public void CloseDocument(bool IsSave)
        {
            if (RevitDocument.IsModified)
                RevitDocument.Close(IsSave);
        }

        /// <summary>
        /// Retrieves and wraps a valid Revit element using its element ID.
        /// </summary>
        /// <param name="elementId">The identifier of the element.</param>
        /// <returns>
        /// The corresponding IAxiomElement instance, or null if
        /// the element is not found or is invalid.
        /// </returns>
        public IAxiomElement GetElementFromDocument(int elementId)
        {
            Element revitElement = RevitDocument.GetElement(new ElementId(elementId));
            if (revitElement != null && revitElement.IsValidObject)
                return new AxiomElement.AxiomElement(this, revitElement);
            else
                return null;
        }

        /// <summary>
        /// Searches for a plan view by name using a case-insensitive
        /// comparison and returns its Axiom wrapper.
        /// </summary>
        /// <param name="viewName">The name of the plan view to retrieve.</param>
        /// <returns>The corresponding IAxiomPlanView wrapper.</returns>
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
