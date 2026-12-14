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
    /// Defines a contract for document-level operations, element
    /// retrieval, document properties, and active view access.
    /// </summary>
    public interface IAxiomDocument
    {
        /// <summary>
        /// Gets the parent application associated with the document.
        /// </summary>
        IAxiomApplication Parent { get; }

        /// <summary>
        /// Gets the name of the document.
        /// </summary>
        string DocumentName { get; }

        /// <summary>
        /// Gets the file path of the document.
        /// </summary>
        string DocumentPath { get; }

        /// <summary>
        /// Closes the document with an option to save modifications.
        /// </summary>
        /// <param name="IsSaveModified">
        /// Indicates whether modified changes should be saved before closing.
        /// </param>
        void CloseDocument(bool IsSaveModified = true);

        /// <summary>
        /// Retrieves an element from the document using its unique element ID.
        /// </summary>
        /// <param name="elementId">The identifier of the element.</param>
        /// <returns>The corresponding IAxiomElement instance.</returns>
        IAxiomElement GetElementFromDocument(int elementId);


        /// <summary>
        /// Gets the currently active plan view of the document.
        /// </summary>
        IAxiomPlanView ActiveView { get; }
    }
}
