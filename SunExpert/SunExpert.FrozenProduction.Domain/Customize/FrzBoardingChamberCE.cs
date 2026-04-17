using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzBoardingChamberCE
    {
        public int? FbcID { get; set; }
        public int? ExpID { get; set; }
        public DateTime? FbcDateBegin { get; set; }
        public DateTime? FbcDateEnd { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public int? FbcQuantityBox { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? FbcExit { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        public byte TypeChamber { get; set; }
        public byte TypeChamberPosition { get; set; }

        public string TypeChamberName { get; set; }
        public string TypeChamberPositionName { get; set; }

        public decimal? FbcNetWeight { get; set; }
        public decimal? FbcGrossWeight { get; set; }
        public decimal? FbcDestareWeight { get; set; }
        public byte? TypePresentationBox { get; set; }
        public string FbcObservations { get; set; }

        // DATOS EXTRAS 
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypePresentationBoxName { get; set; }
        public string UwoOrderProductionID { get; set; }
        public string UwoLinePackingID { get; set; }
        public string UfdProductionCenter { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public string UwoCustomerID { get; set; }
        public decimal? ExpWeightNet { get; set; }
        public decimal? ExpGrossWeight { get; set; }
        public decimal? ExpDestareWeight { get; set; }

        // filtros 
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }

        public int PalletInChamber { get; set; }
        public int TypeChamberCapacity { get; set; }
        public int PalletAvailableUnit { get; set; }
        public int FbcPosition { get; set; }
        public int FbcDayNew { get; set; }
        public DateTime FbcDateNewBegin { get; set; }
        public DateTime FbcDateNewEnd { get; set; }

    }
}
