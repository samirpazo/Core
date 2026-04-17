using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        GenScrud GenScrud_Save(GenScrud obj);
        List<GenScrud> GenScrud_L(GenScrudFilter obj);
    }
}
