namespace Sunexpert.FreshProduction.Domain
{
    public class PrfWeighedByBatchGuideCE
    {

        public int RcfID { get; set; }
        public int? Sampling { get; set; } //VERIFICAR SI YA FUE MUESTRADO TANTO EN BRIX COMO EN DAMAGE
        public int? RcfGngID { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public byte? TypeDoor { get; set; }
        public string TypeDoorName { get; set; }
        public byte? WpbInProcess { get; set; }
        public byte? SecStatus { get; set; }

        public decimal? TypeChargePrice { get; set; } //Peso Jaba segun carga
        public decimal? TypeChargeWeighedPal { get; set; } //Peso Parihuela segun Carga
        public string TypeChargeName { get; set; }
        public byte? TypeCharge { get; set; }
        public decimal? WpcMin { get; set; }
        public decimal? WpcMax { get; set; }

        public int? inProcessTerminated { get; set; }
        public int? inProcess { get; set; }
        //public string TypeDoorName { get; set; }





        //ADICIONALES
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeCultive { get; set; }
        public string PrdCardName { get; set; }
        public string FltName { get; set; }
        public int? QuantityJabas { get; set; }


        public string FagName { get; set; }


        //muestreo
        public int? SampleBrix { get; set; }
        public int? SampleDamage { get; set; }

        public int? NumGroupDef { get; set; }


    }
}
