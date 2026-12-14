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
    /// Defines a contract for plan view properties, element retrieval,
    /// and connected element traversal.
    /// </summary>
    public interface IAxiomPlanView
    {
        /// <summary>
        /// Gets the unique element identifier of the plan view.
        /// </summary>
        int Id { get; }

        /// <summary>
        /// Gets the name of the plan view.
        /// </summary>
        string ViewName { get; }

        /// <summary>
        /// Gets the parent document associated with the plan view.
        /// </summary>
        IAxiomDocument ParentDocument { get; }

        /// <summary>
        /// Retrieves an element within the plan view using its element ID.
        /// </summary>
        /// <param name="elementId">The identifier of the element.</param>
        /// <returns>The corresponding IAxiomElement instance.</returns>
        IAxiomElement GetElementInView(int elementId);

        /// <summary>
        /// Retrieves all elements within the scope of the plan view.
        /// </summary>
        /// <returns>A collection of IAxiomElement instances.</returns>
        List<IAxiomElement> GetAllElementsInView();

        /// <summary>
        /// Retrieves elements connected to the specified element.
        /// </summary>
        /// <param name="axiomElement">The source element.</param>
        /// <returns>A collection of connected IAxiomElement instances.</returns>
        List<IAxiomElement> GetListOfConnectedElement(IAxiomElement axiomElement);

        
    }
}
