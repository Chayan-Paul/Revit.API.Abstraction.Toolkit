using Autodesk.Revit.DB;
using Revit_Library.AxiomEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Revit_Library.AxiomElement
{
    /// <summary>
    /// Provides an abstraction over the native Revit Element
    /// for accessing element properties and category information.
    /// </summary>
    internal class AxiomElement : IAxiomElement
    {
        private readonly Element RevitElement;
        private readonly IAxiomDocument AxiomDocument;

        /// <summary>
        /// Gets the underlying native Revit Element instance.
        /// </summary>
        internal Element NativeObject => RevitElement;

        /// <summary>
        /// Initializes the element wrapper using the parent Axiom
        /// document and native Revit element.
        /// </summary>
        /// <param name="axiomDocument">The parent Axiom document.</param>
        /// <param name="revitElement">The native Revit element.</param>
        internal AxiomElement(IAxiomDocument axiomDocument, Element revitElement)
        {
            AxiomDocument = axiomDocument;
            RevitElement = revitElement;
        }

        /// <summary>
        /// Gets the unique identifier of the element within its document.
        /// </summary>
        public int Id => RevitElement.Id.IntegerValue;

        /// <summary>
        /// Gets the name of the element.
        /// </summary>
        public string Name => RevitElement.Name;

        /// <summary>
        /// Maps the native Revit built-in category to the corresponding
        /// Axiom built-in category, maintaining independence from
        /// native Revit category definitions.
        /// </summary>
        /// <returns>
        /// The corresponding Axiom built-in category, or Unknown
        /// if the category is unavailable or unsupported.
        /// </returns>
        //This method maps the Revit BuiltInCategory to the AxiomEnum BuiltInCategory. If the category is not recognized, it returns AxiomEnum.Category.BuiltInCategory.Unknown.
        public AxiomEnum.Category.BuiltInCategory GetElementCategory()
        {
            switch (RevitElement.Category?.Id.IntegerValue)
            {
                case (int)BuiltInCategory.OST_Walls:
                    return AxiomEnum.Category.BuiltInCategory.Walls;
                case (int)BuiltInCategory.OST_Floors:
                    return AxiomEnum.Category.BuiltInCategory.Floors;
                case (int)BuiltInCategory.OST_Ceilings:
                    return AxiomEnum.Category.BuiltInCategory.Ceilings;
                case (int)BuiltInCategory.OST_Roofs:
                    return AxiomEnum.Category.BuiltInCategory.Roofs;
                case (int)BuiltInCategory.OST_Doors:
                    return AxiomEnum.Category.BuiltInCategory.Doors;
                case (int)BuiltInCategory.OST_Windows:
                    return AxiomEnum.Category.BuiltInCategory.Windows;
                case (int)BuiltInCategory.OST_Furniture:
                    return AxiomEnum.Category.BuiltInCategory.Furniture;
                case (int)BuiltInCategory.OST_PlumbingFixtures:
                    return AxiomEnum.Category.BuiltInCategory.PlumbingFixtures;
                case (int)BuiltInCategory.OST_ElectricalFixtures:
                    return AxiomEnum.Category.BuiltInCategory.ElectricalFixtures;
                case (int)BuiltInCategory.OST_MechanicalEquipment:
                    return AxiomEnum.Category.BuiltInCategory.MechanicalEquipment;
                case (int)BuiltInCategory.OST_PipeCurves:
                    return AxiomEnum.Category.BuiltInCategory.Pipes;
                case (int)BuiltInCategory.OST_DuctCurves:
                    return AxiomEnum.Category.BuiltInCategory.Ducts;
                case (int)BuiltInCategory.OST_Conduit:
                    return AxiomEnum.Category.BuiltInCategory.Conduits;
                case (int)BuiltInCategory.OST_CableTray:
                    return AxiomEnum.Category.BuiltInCategory.CableTray;
                default:
                    return AxiomEnum.Category.BuiltInCategory.Unknown;
            }

        }
    }
}
