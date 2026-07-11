using Revit_Library.AxiomEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomElement
{
    public interface IAxiomElement 
    {
        int Id { get; }

        string Name { get;}       

        AxiomEnum.Category.BuiltInCategory GetElementCategory();

    }
}
