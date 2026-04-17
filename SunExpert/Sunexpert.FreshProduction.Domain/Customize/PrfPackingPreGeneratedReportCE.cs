using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfPackingPreGeneratedReportCE
    {

        public string Fecha { get; set; }
        public int? Semana { get; set; }
        public int? Pallet { get; set; }

        public string Turno { get; set; }
        public string Calibre { get; set; }
        //
        public string Fruta_x_Caja { get; set; }
        //RcfID
        public string Lote { get; set; }
        public string Zona { get; set; }
        //VrtName
        public string Variedad { get; set; }
        public string Cultivo { get; set; }
        //linea de negocio maritimo
        public string Tipo_Cultivo { get; set; }
        public string Calidad { get; set; } //falta calida primera
        //numero de proceso S22022283,S22022272
        //Fecha tratamiento tanket
        //PRESENTACION
        // 
        public string Cliente { get; set; }
        public string Tipo_Caja { get; set; }
        public string Tipo_Empacado { get; set; }
        //tipo stiker - empaque
        public int Cantidad_Cajas { get; set; } //numero de cajas - armado empaque


        public int? N_Embarque { get; set; } //numero de embarque empaque 
        public string N_Container { get; set; } //numero de contenedor ||
        public int? Order_ID { get; set; }//order de venta ||
        public decimal? Peso_Pallet { get; set; } //peso prepacking ||

        public DateTime? PrintDate { get; set; }

        public string Fecha_Tratamiento { get; set; }

        
        
        /*  
        public decimal? Peso_Caja { get; set; }

         
        //ItemName    
       // public string CardName { get; set; }
        
        public string PltMesh { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public int PppPositionNumber { get; set; }
        public string TypeDestinyPacking { get; set; }
        public string PltIDName { get; set; }      
       
        public string TypeZonLocationName { get; set; }
       
        */


    }
}
