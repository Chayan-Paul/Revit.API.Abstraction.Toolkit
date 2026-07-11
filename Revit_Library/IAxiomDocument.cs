using Autodesk.Revit.DB;
using Revit_Library.AxiomElement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library
{
    public interface IAxiomDocument
    {
        IAxiomApplication Parent { get; }       
        string DocumentName { get; }
        string DocumentPath { get; }       
        void CloseDocument(bool IsSaveModified = true);             
        IAxiomElement GetElementFromDocument(int elementId);    
    }
}
