using System;
using System.Collections.Generic;

namespace Address.Lib;

public static class EnumsMap
{
    public static Dictionary<SubjectRfType, string> SubjectRfTypeMap = new()
    {
        { SubjectRfType.Republic, "Республика" },
        { SubjectRfType.Krai, "Край" },
        { SubjectRfType.Oblast, "Область" },
        { SubjectRfType.FederalCity, "Город федерального значения" },
        { SubjectRfType.AutonomousOblast, "Автономная область" },
        { SubjectRfType.AutonomousOkrug, "АО (автономный округ)" },
        { SubjectRfType.FederalTerritory, "Федеральная территория"}
    };
    
    public static Dictionary<MunicipalityType, string> MunicipalityTypeMap = new ()
    {
        {MunicipalityType.MunicipalDistrict, "Муниципальный район"},
        {MunicipalityType.MunicipalOkrug, "Муниципальный округ"},
        {MunicipalityType.UrbanOkrug, "Городской округ"},
        {MunicipalityType.UrbanOkrugWithDivision, "Городской округ с внутригородским делением"},
        {MunicipalityType.IntracityTerritory, "Внутригородская территория города федерального значения"}
    };

    public static string ToDisplay<TType>(TType type, Dictionary<TType, string> map)
    where TType : struct, Enum
        => map[type];
}