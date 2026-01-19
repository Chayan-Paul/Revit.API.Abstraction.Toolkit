using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomElement
{
    internal class AxiomElement : IAxiomElement
    {
        private readonly Element RevitElement;
        internal IAxiomDocument AxiomDocument;
        internal AxiomElement(IAxiomDocument axiomDocument,Element revitElement)
        {            
            AxiomDocument = axiomDocument;
            RevitElement = revitElement;
        }
        public int Id => RevitElement.Id.IntegerValue;

        public string Name => RevitElement.Name;

    }
}
