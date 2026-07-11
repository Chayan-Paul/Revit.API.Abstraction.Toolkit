using Revit_Library.AxiomElement;
using Revit_Library.AxiomEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomView
{
    public interface IAxiomPlanView
    {
        int Id { get; }
        string ViewName { get; }

        IAxiomDocument ParentDocument { get; }

        IAxiomElement GetElementInView(int elementId);

        List<IAxiomElement> GetAllElementsInView();

        List<IAxiomElement> GetListOfConnectedElement(IAxiomElement axiomElement);

        
    }
}
