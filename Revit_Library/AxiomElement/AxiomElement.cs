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
    internal class AxiomElement : IAxiomElement
    {
        private readonly Element RevitElement;
        internal IAxiomDocument AxiomDocument;
        internal Element NativeObject => RevitElement;
        internal AxiomElement(IAxiomDocument axiomDocument, Element revitElement)
        {
            AxiomDocument = axiomDocument;
            RevitElement = revitElement;
        }
        public int Id => RevitElement.Id.IntegerValue;

        public string Name => RevitElement.Name;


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
