using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain.Customize
{
    /// <summary>
    /// Custom entity that holds all 4 result sets from GenPositionProfileCE_P_All stored procedure
    /// </summary>
    public class GenPositionProfileAllCE
    {
        public List<GenPositionProfileMinMaxCE> MinMax { get; set; }
        public List<GenPositionProfileTechnicalSkillsCE> TechnicalSkills { get; set; }
        public List<GenPositionProfileToolsCE> Tools { get; set; }
        public List<GenPositionProfileExperienceCE> Experience { get; set; }

        public GenPositionProfileAllCE()
        {
            MinMax = new List<GenPositionProfileMinMaxCE>();
            TechnicalSkills = new List<GenPositionProfileTechnicalSkillsCE>();
            Tools = new List<GenPositionProfileToolsCE>();
            Experience = new List<GenPositionProfileExperienceCE>();
        }
    }

    /// <summary>
    /// Result set 1: Min/Max requirements for profile types
    /// </summary>
    public class GenPositionProfileMinMaxCE
    {
        public string TypeProfileText { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
    }

    /// <summary>
    /// Result set 2: Technical skills with qualification levels
    /// </summary>
    public class GenPositionProfileTechnicalSkillsCE
    {
        public string TypeProfileText { get; set; }
        public string PprDescription { get; set; }
        public string Basic { get; set; }
        public string Intermediate { get; set; }
        public string Advanced { get; set; }
    }

    /// <summary>
    /// Result set 3: Tools/Software with proficiency levels (1-4)
    /// </summary>
    public class GenPositionProfileToolsCE
    {
        public string TypeProfileText { get; set; }
        public string PprDescription { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
        public string Value3 { get; set; }
        public string Value4 { get; set; }
    }

    /// <summary>
    /// Result set 4: Experience requirements in years
    /// </summary>
    public class GenPositionProfileExperienceCE
    {
        public string PprDescription { get; set; }
        public string TimeDescription { get; set; }
    }
}
