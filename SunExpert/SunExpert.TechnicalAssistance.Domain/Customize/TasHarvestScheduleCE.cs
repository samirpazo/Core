using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasHarvestScheduleCE
    {
        public int HvsID { get; set; }
        public int HvsNumber { get; set; }
        public DateTime HvsDate { get; set; }
        public byte TypeService { get; set; }
        public string TypeServiceText { get; set; }
        public int TypeOrigin { get; set; }
        public string TypeOriginText { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveText { get; set; }
        public string FagAddress { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropText { get; set; }
        public string TypeBalerText { get; set; }
        public byte? TypeBaler { get; set; }
        public string HvsCultiveTypeText { get; set; }
        public int? TypeDestination { get; set; }
        public string TypeDestinationText { get; set; }
        public byte? TypeCharge { get; set; }
        public int? TypeProcessingPlant { get; set; }
        public string TypeCertificationName { get; set; }
        public int? TcrID { get; set; }
        public string TypeProcessingPlantText { get; set; }
        public int? ZonID { get; set; }
        public string DefZonText { get; set; }
        public string FagCodeSenasa { get; set; }
        public int SzoID { get; set; }
        public string DefSzoText { get; set; }
        public int? PrdID { get; set; }
        public string PrdText { get; set; }
        public string PrdDocumentNumber { get; set; }
        public int? FagID { get; set; }
        public string FagName { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public int VrtID { get; set; }
        public string VrtDescription { get; set; }
        public int? HvsQuantity { get; set; }
        public string Observation { get; set; }
        public byte? HvsStatus { get; set; }
        public string HvsStatusText { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? GenSuperviceID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? HvsBeginDate { get; set; }
        public DateTime? HvsEndDate { get; set; }
        public int? HvsState { get; set; }
        public string VehPlate { get; set; }
        public string VehPlateMaterials { get; set; }

        public byte? Earning { get; set; }

        public int? NtpSuperviceID { get; set; }
        public int? NtpSuperviceID2 { get; set; }
        public int? FrmID { get; set; }
        public int? AmountTotalJaba { get; set; }
        public byte? TypeEntryMerchandise { get; set; }


        public string PrsDocumentNumberDriver { get; set; }
        public string NpdFullNameDriver { get; set; }
        public string NpdDocumentNumberDriver { get; set; }
        public string NpdLastNameDriver { get; set; }
        public string NpdNameDrive { get; set; }
        public string FagUbigeoFundName { get; set; }
        public string UbgDepartament { get; set; }
        public string UbgProvince { get; set; }
        public string UbgDistrict { get; set; }
        public string DepUbigeoFarm { get; set; }
        public string ProUbigeoFarm { get; set; }
        public string DisUbigeoFarm { get; set; }
        public string FltDocSenasa {  get; set; }
        public string VehPlateForeman { get; set; }
        public string NpdLastNameDriverForeman { get; set; }
        public string NpdNameDriverForeman { get; set; }
        public string NpdDocumentNumberDriverForeman { get; set; }
        public string PrsDocumentNumberDriverForeman { get; set; }
        public byte? TypeNegociation { get; set; }
        public string TypeNegociationName { get; set; }
        public string PlateTransportePersonal { get; set; }
        public byte? TypePriceCategory { get; set; }
    }
}