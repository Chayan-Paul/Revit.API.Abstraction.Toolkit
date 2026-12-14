using Revit_Library.AxiomEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomElement
{
    /// <summary>
    /// Defines a contract for accessing element properties
    /// and category information.
    /// </summary>
    public interface IAxiomElement 
    {
        /// <summary>
        /// Gets the unique identifier of the element within its document.
        /// </summary>
        int Id { get; }

        /// <summary>
        /// Gets the name of the element.
        /// </summary>
        string Name { get;}

        /// <summary>
        /// Retrieves the built-in category associated with the element.
        /// </summary>
        /// <returns>The corresponding Axiom built-in category.</returns>
        AxiomEnum.Category.BuiltInCategory GetElementCategory();

    }
}
