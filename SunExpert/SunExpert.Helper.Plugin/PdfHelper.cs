using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Data;

namespace SunExpert.Helper.Plugin
{
    public class PdfHelper
    {
        public string ReqNumber { get; set; }
        public string StoragePath { get; set; }
        public string PrintingFormat { get; set; }
        public string LogoPatch { get; set; }
        public string Date { get; set; }
        public string UserName { get; set; }
        public int? ReqID { get; set; }
        public int? DocNumOutput { get; set; }
        public string PersonDispatched { get; set; }
        public string PersonCollected { get; set; }

        public static class PdfGenerate
        {
            //metodo de generacion pdf basico
            // Auto-implemented properties.

            public static void ToPdfGeneral(PdfHelper obj, DataTable dataTable)
            {
                try
                {
                    using (StringWriter sw = new StringWriter())
                    {
                        Rectangle size = PageSize.GetRectangle(obj.PrintingFormat);

                        //Creamos un tipo de archivo que solo se cargará en la memoria principal
                        Document document = new Document(size);
                        //se puede configurar margenes y ello
                        //Document pdfDoc = new Document(size, 10f, 10f, 10f, 0f);

                        //Creamos la instancia para generar el archivo PDF
                        //Le pasamos el documento creado arriba y con capacidad para abrir o Crear y de nombre Mi_Primer_PDF
                        PdfWriter.GetInstance(document, new FileStream(obj.StoragePath + obj.ReqNumber + ".pdf", FileMode.OpenOrCreate));

                        // Se le coloca el título y el autor
                        // **Nota: Esto no será visible en el documento
                        document.AddTitle("Generado SunExpert");
                        document.AddCreator("SunExpert.-");

                        //Abrimos el documento
                        document.Open();

                        // Se crea el tipo de Font que vamos utilizar
                        iTextSharp.text.Font _columnFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                        iTextSharp.text.Font _rowsFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 6, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                        iTextSharp.text.Font _valuesFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                        //Cabecera ------ de documentos            
                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(@obj.LogoPatch + "LogoSunshine.png");
                        img.SetAbsolutePosition(0, 200);
                        img.ScaleToFit(115f, 50F);
                        document.Add(img);

                        Font LineBreak = FontFactory.GetFont("Arial", size: 3);

                        //numeracion de documentos
                        Paragraph numberdocument = new Paragraph(string.Format("N°:" + obj.ReqNumber));
                        numberdocument.Alignment = 2;
                        numberdocument.Font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.BOLD, BaseColor.RED);
                        document.Add(numberdocument);

                        document.Add(new Paragraph(string.Format("SUNSHINE EXPORT S.A.C"), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 11, iTextSharp.text.Font.BOLD)));
                        document.Add(new Paragraph(string.Format("Car. Tambogrande Las Lomas KM 1077 +179M"), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 8, iTextSharp.text.Font.BOLD)));
                        document.Add(new Paragraph(string.Format("Tambogrande - Piura"), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 8, iTextSharp.text.Font.BOLD)));

                        document.Add(new Paragraph("\n", LineBreak));

                        Paragraph head = new Paragraph(string.Format("CONSUMO INTERNO"), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.BOLD));
                        head.SpacingBefore = 1;
                        head.SpacingAfter = 0;
                        head.Alignment = 1; //0-Left, 1 middle,2 Right
                        document.Add(head);
                        document.Add(Chunk.NEWLINE);

                        document.Add(new Paragraph("\n", LineBreak));

                        document.Add(new Paragraph(string.Format("FECHA:" + obj.Date.ToString()), _valuesFont));
                        document.Add(new Paragraph(string.Format("USUARIO:" + obj.UserName), _valuesFont));
                        document.Add(new Paragraph(string.Format("REQUERIMIENTO:" + obj.ReqID.ToString()), _valuesFont));
                        document.Add(new Paragraph(string.Format("SALIDA DE MERCANCIA:" + obj.DocNumOutput.ToString()), _valuesFont));

                        document.Add(new Paragraph("\n", LineBreak));

                        if (dataTable.Rows.Count > 0)
                        {
                            //// Se crean las tablas (en este caso 3)
                            PdfPTable tblReqNumber = new PdfPTable(dataTable.Columns.Count);
                            tblReqNumber.WidthPercentage = 100;
                            tblReqNumber.HorizontalAlignment = Element.ALIGN_CENTER;
                            // Esta es la primera fila
                            for (int i = 0; i < dataTable.Columns.Count; i++)
                            {

                                //tblReqNumber.AddCell(dataTable.Columns[i].ToString());
                                tblReqNumber.AddCell(new Phrase(dataTable.Columns[i].ToString(), _columnFont));


                            }
                            for (int i = 0; i < dataTable.Rows.Count; i++)
                            {
                                for (int j = 0; j < dataTable.Columns.Count; j++)
                                {
                                    tblReqNumber.AddCell(new Phrase(dataTable.Rows[i][j].ToString(), _rowsFont));
                                    //tblReqNumber.AddCell(dataTable.Rows[i][j].ToString());
                                }

                            }
                            // Finalmente, se añade la tabla al documento PDF y se cierra el documento
                            document.Add(tblReqNumber);
                        }

                        Paragraph dispacht = new Paragraph(string.Format("POR ALMACÉN"), _valuesFont);
                        dispacht.Alignment = 0; //0-Left, 1 middle,2 Right
                        document.Add(dispacht);

                        Paragraph firma = new Paragraph(string.Format("FIRMA Y NOMBRE"), _valuesFont);
                        firma.Alignment = 0; //0-Left, 1 middle,2 Right
                        document.Add(firma);

                        Paragraph PersonDispatched = new Paragraph(string.Format(obj.PersonDispatched), _valuesFont);
                        PersonDispatched.Alignment = 0; //0-Left, 1 middle,2 Right
                        document.Add(PersonDispatched);

                        Paragraph recibed = new Paragraph(string.Format("RECIBÍ CONFORME"), _valuesFont);
                        recibed.Alignment = 2; //0-Left, 1 middle,2 Right
                        document.Add(recibed);

                        firma.Alignment = 2; //0-Left, 1 middle,2 Right
                        document.Add(firma);

                        Paragraph PersonCollected = new Paragraph(string.Format(obj.PersonCollected), _valuesFont);
                        PersonCollected.Alignment = 2; //0-Left, 1 middle,2 Right
                        document.Add(PersonCollected);

                        //Cerramos el documento
                        document.Close();


                        //Console.WriteLine("El archivo ha sido creado");

                        //Para que no se cierre la cónsola, hasta que presionemos alguna tecla
                        //Console.ReadLine();
                    }
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                }

            }
            //metodo de generacion pdf con tablas
            
        }
    }
   
}
