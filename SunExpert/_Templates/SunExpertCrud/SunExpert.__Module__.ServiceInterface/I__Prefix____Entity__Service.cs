using System.Collections.Generic;
using SunExpert.__Module__.Domain.Entity;
using SunExpert.__Module__.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.__Module__.ServiceInterface
{
    public partial interface I__Module__Service
    {
        __Prefix____Entity__ __Prefix____Entity___Save(__Prefix____Entity__ obj);
        DataTableAdapter __Prefix____Entity___P(DataTableRequest dt);
        List<__Prefix____Entity__CE> __Prefix____Entity___L();
    }
}