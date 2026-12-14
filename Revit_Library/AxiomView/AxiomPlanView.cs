
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Electrical;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Revit_Library.AxiomElement;
using Revit_Library.AxiomEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomView
{
    /// <summary>
    /// Provides an abstraction over the native Revit ViewPlan
    /// for view properties, element retrieval, category filtering,
    /// and MEP element connectivity.
    /// </summary>
    internal class AxiomPlanView : IAxiomPlanView
    {
        private readonly Autodesk.Revit.DB.ViewPlan RevitPlanView;

        internal IAxiomDocument AxiomDocument;

        /// <summary>
        /// Gets the underlying native Revit ViewPlan instance.
        /// </summary>
        internal ViewPlan NativeObj => RevitPlanView;

        /// <summary>
        /// Initializes the plan view wrapper using the parent Axiom
        /// document and native Revit plan view.
        /// </summary>
        /// <param name="axiomDocument">The parent Axiom document.</param>
        /// <param name="viewPlan">The native Revit plan view.</param>
        internal AxiomPlanView(IAxiomDocument axiomDocument, Autodesk.Revit.DB.ViewPlan viewPlan)
        {
            AxiomDocument = axiomDocument;
            RevitPlanView = viewPlan;
        }

        /// <summary>
        /// Gets the element identifier of the plan view.
        /// </summary>
        public int Id => RevitPlanView.Id.IntegerValue;
        /// <summary>
        /// Gets the name of the plan view.
        /// </summary>
        public string ViewName => RevitPlanView.Name;

        /// <summary>
        /// Gets the parent Axiom document associated with the plan view.
        /// </summary>
        public IAxiomDocument ParentDocument => AxiomDocument;

        /// <summary>
        /// Retrieves all valid element instances within the scope
        /// of the plan view, excluding element types.
        /// </summary>
        /// <returns>A collection of IAxiomElement instances.</returns>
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

        /// <summary>
        /// Retrieves a valid element within the plan view
        /// using its element identifier.
        /// </summary>
        /// <param name="elementId">The identifier of the element.</param>
        /// <returns>
        /// The corresponding IAxiomElement instance, or null
        /// if the element is not found or is invalid.
        /// </returns>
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

        /// <summary>
        /// Retrieves all valid element instances belonging to the
        /// specified category within the plan view.
        /// </summary>
        /// <param name="category">The category used to filter elements.</param>
        /// <returns>A collection of matching IAxiomElement instances.</returns>
        public List<IAxiomElement> GetListOfElementsByCategory(AxiomEnum.Category.BuiltInCategory category)
        {
            List<IAxiomElement> elementsByCategory = new List<IAxiomElement>();

            List<Element> revitElements = new Autodesk.Revit.DB.FilteredElementCollector(RevitPlanView.Document, RevitPlanView.Id)
                 .WhereElementIsNotElementType()
                 .ToElements()
                 .Where(e => e.Category != null && (AxiomEnum.Category.BuiltInCategory)e.Category.Id.IntegerValue == category)
                 .ToList();

            if (revitElements != null && revitElements.Count > 0)
            {
                foreach (var element in revitElements)
                {
                    if (element != null && element.IsValidObject)
                        elementsByCategory.Add(new AxiomElement.AxiomElement(AxiomDocument, element));
                }
            }

            return elementsByCategory;
        }

        /// <summary>
        /// Retrieves connected elements by examining the connectors
        /// of supported MEP elements within the plan view that
        /// belong to the category of the specified element.
        /// </summary>
        /// <param name="axiomElement">
        /// The reference element used to determine the MEP category.
        /// </param>
        /// <returns>A collection of connected IAxiomElement instances.</returns>
        public List<IAxiomElement> GetListOfConnectedElement(IAxiomElement axiomElement)
        {
            List<IAxiomElement> connectedElements = new List<IAxiomElement>();
            AxiomEnum.Category.BuiltInCategory category = axiomElement.GetElementCategory();
            if (category == AxiomEnum.Category.BuiltInCategory.Pipes)
            {
                List<Pipe> pipes = new FilteredElementCollector(RevitPlanView.Document, RevitPlanView.Id)
                     .OfClass(typeof(Pipe))
                     .Cast<Pipe>()
                     .ToList();

                pipes.ForEach(pipeItem =>
                {
                    ConnectedElement(pipeItem, ref connectedElements);
                });
            }
            else if (category == AxiomEnum.Category.BuiltInCategory.Ducts)
            {
                List<Duct> ducts = new FilteredElementCollector(RevitPlanView.Document, RevitPlanView.Id)
                      .OfClass(typeof(Duct))
                      .Cast<Duct>()
                      .ToList();
                ducts.ForEach(ductItem =>
                {
                    ConnectedElement(ductItem, ref connectedElements);
                });
            }
            else if (category == AxiomEnum.Category.BuiltInCategory.CableTray)
            {
                List<CableTray> cableTrays = new FilteredElementCollector(RevitPlanView.Document, RevitPlanView.Id)
                    .OfClass(typeof(CableTray))
                    .Cast<CableTray>()
                    .ToList();
                cableTrays.ForEach(cableTrayItem =>
                {
                    ConnectedElement(cableTrayItem, ref connectedElements);
                });
            }
            else if (category == AxiomEnum.Category.BuiltInCategory.Conduits)
            {
                List<Conduit> conduits = new FilteredElementCollector(RevitPlanView.Document, RevitPlanView.Id)
                    .OfClass(typeof(Conduit))
                    .Cast<Conduit>()
                    .ToList();
                conduits.ForEach(conduitItem =>
                {
                    ConnectedElement(conduitItem, ref connectedElements);
                });
            }

            return connectedElements;
        }

        /// <summary>
        /// Examines the connectors of a supported MEP element
        /// and adds the referenced connected elements to the
        /// supplied collection, excluding the source element itself.
        /// </summary>
        /// <param name="element">The source MEP element.</param>
        /// <param name="connectedElements">
        /// The collection used to accumulate connected elements.
        /// </param>
        private void ConnectedElement(Element element, ref List<IAxiomElement> connectedElements)
        {
            if (element != null)
            {
                if (element is Pipe pipe)
                {
                    ConnectorSet connectorSet = pipe.ConnectorManager.Connectors;
                    foreach (Connector connector in connectorSet)
                    {
                        if (connector.IsConnected)
                        {
                            ConnectorSet connectedConnectors = connector.AllRefs;
                            foreach (Connector connectedConnector in connectedConnectors)
                            {
                                Element connectedElement = connectedConnector.Owner;
                                if (connectedElement != null && connectedElement.Id.IntegerValue != element.Id.IntegerValue)
                                {
                                    connectedElements.Add(new AxiomElement.AxiomElement(AxiomDocument, connectedElement));
                                }
                            }
                        }
                    }

                }
                else if (element is Duct duct)
                {
                    ConnectorSet connectorSet = duct.ConnectorManager.Connectors;
                    foreach (Connector connector in connectorSet)
                    {
                        if (connector.IsConnected)
                        {
                            ConnectorSet connectedConnectors = connector.AllRefs;
                            foreach (Connector connectedConnector in connectedConnectors)
                            {
                                Element connectedElement = connectedConnector.Owner;
                                if (connectedElement != null && connectedElement.Id.IntegerValue != element.Id.IntegerValue)
                                {
                                    connectedElements.Add(new AxiomElement.AxiomElement(AxiomDocument, connectedElement));
                                }
                            }
                        }
                    }

                }
                else if (element is CableTray cableTray)
                {

                    ConnectorSet connectorSet = cableTray.ConnectorManager.Connectors;
                    foreach (Connector connector in connectorSet)
                    {
                        if (connector.IsConnected)
                        {
                            ConnectorSet connectedConnectors = connector.AllRefs;
                            foreach (Connector connectedConnector in connectedConnectors)
                            {
                                Element connectedElement = connectedConnector.Owner;
                                if (connectedElement != null && connectedElement.Id.IntegerValue != element.Id.IntegerValue)
                                {
                                    connectedElements.Add(new AxiomElement.AxiomElement(AxiomDocument, connectedElement));
                                }
                            }
                        }
                    }

                }
                else
                {

                }
            }

        }
    }
}
