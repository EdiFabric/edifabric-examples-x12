using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Examples.X12.Common;
using EdiFabric.Framework.Readers;
using EdiFabric.Framework.Writers;
using EdiFabric.Templates.X12004010;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EdiFabric.Examples.X12.T850
{
    class Program
    {
        static void Main(string[] args)
        {
            License.EnsureToken(Config.TrialSerialKey, 3600);
            Read();
            Write();
        }

        /// <summary>
        /// Read Purchase Order
        /// </summary>
        static void Read()
        {
            var ediStream = File.OpenRead(Directory.GetCurrentDirectory() + Config.TestFilesPath + @"\X12\PurchaseOrder.txt");

            List<IEdiItem> ediItems;
            using (var ediReader = new X12Reader(ediStream, "EdiFabric.Examples.X12.Templates"))
                ediItems = ediReader.ReadToEnd().ToList();

            var transactions = ediItems.OfType<TS850>();

            foreach (var transaction in transactions)
            {
                if (transaction.HasErrors)
                {
                    //  partially parsed
                    var errors = transaction.ErrorContext.Flatten();
                }
            }
        }

        /// <summary>
        /// Write Purchase Order
        /// </summary>
        static void Write()
        {
            var transaction = BuildPurchaseOrder("1");

            using (var stream = new MemoryStream())
            {
                using (var writer = new X12Writer(stream))
                {
                    writer.Write(SegmentBuilders.BuildIsa("1"));
                    writer.Write(SegmentBuilders.BuildGs("1"));
                    writer.Write(transaction);
                }

                var ediString = stream.LoadToString();
            }
        }

        /// <summary>
        /// Build purchase order.
        /// </summary>
        public static TS850 BuildPurchaseOrder(string controlNumber)
        {
            var result = new TS850();

            result.ST = new ST();
            result.ST.TransactionSetIdentifierCode_01 = "850";
            result.ST.TransactionSetControlNumber_02 = controlNumber.PadLeft(9, '0');

            result.BEG = new BEG();
            result.BEG.TransactionSetPurposeCode_01 = "00";
            result.BEG.PurchaseOrderTypeCode_02 = "SA";
            result.BEG.PurchaseOrderNumber_03 = "XW-7847";
            result.BEG.Date_05 = "20250301";
            result.BEG.AcknowledgmentType_07 = "NA";

            //  Repeating PER
            result.PER = new List<PER>();

            var per = new PER();
            per.ContactFunctionCode_01 = "BD";
            per.Name_02 = "FELIX HARPER";
            per.CommunicationNumberQualifier_03 = "TE";
            per.CommunicationNumber_04 = "7205557180";
            result.PER.Add(per);

            //  Repeating TAX
            result.TAX = new List<TAX>();

            var tax = new TAX();
            tax.TaxIdentificationNumber_01 = "42565784";
            tax.LocationQualifier_02 = "SP";
            tax.LocationIdentifier_03 = "CA";
            tax.TaxExemptCode_12 = "9";
            result.TAX.Add(tax);

            //  Repeating N1 Loops
            result.N1Loop = new List<Loop_N1_850>();

            //  Begin N1 Loop
            var n1Loop = new Loop_N1_850();

            n1Loop.N1 = new N1();
            n1Loop.N1.EntityIdentifierCode_01 = "BY";
            n1Loop.N1.Name_02 = "COPPERLINE MANUFACTURING";
            n1Loop.N1.IdentificationCodeQualifier_03 = "9";
            n1Loop.N1.IdentificationCode_04 = "3790178823833";

            //  Repeating N2
            n1Loop.N2 = new List<N2>();

            var n2 = new N2();
            n2.Name_01 = "KESTREL AEROSTRUCTURES";
            n1Loop.N2.Add(n2);

            //  Repeating N3
            n1Loop.N3 = new List<N3>();

            var n3 = new N3();
            n3.AddressInformation_01 = "88 FOUNDRY ROW";
            n1Loop.N3.Add(n3);

            //  Repeating N4
            n1Loop.N4 = new List<N4>();

            var n4 = new N4();
            n4.CityName_01 = "ASHLAND";
            n4.StateorProvinceCode_02 = "CA";
            n4.PostalCode_03 = "98710";
            n1Loop.N4.Add(n4);

            //  End N1 Loop
            result.N1Loop.Add(n1Loop);

            //  Repeating PO1 Loops
            result.PO1Loop = new List<Loop_PO1_850>();

            //  Begin PO1 Loop
            var pO1Loop = new Loop_PO1_850();

            pO1Loop.PO1 = new PO1();
            pO1Loop.PO1.AssignedIdentification_01 = "1";
            pO1Loop.PO1.QuantityOrdered_02 = "25";
            pO1Loop.PO1.UnitorBasisforMeasurementCode_03 = "EA";
            pO1Loop.PO1.UnitPrice_04 = "36";
            pO1Loop.PO1.BasisofUnitPriceCode_05 = "PE";
            pO1Loop.PO1.ProductServiceIDQualifier_06 = "MG";
            pO1Loop.PO1.ProductServiceID_07 = "SKC-0726";

            //  Repeating MEA
            pO1Loop.MEA = new List<MEA>();

            var mea = new MEA();
            mea.MeasurementReferenceIDCode_01 = "WT";
            mea.MeasurementQualifier_02 = "WT";
            mea.MeasurementValue_03 = "10";
            mea.CompositeUnitofMeasure_04 = new C001();
            mea.CompositeUnitofMeasure_04.UnitorBasisforMeasurementCode_01 = "OZ";
            pO1Loop.MEA.Add(mea);

            pO1Loop.IT8 = new IT8();
            pO1Loop.IT8.ProductServiceSubstitutionCode_07 = "B0";

            //  Repeating SCH Loops
            pO1Loop.SCHLoop = new List<Loop_SCH_850>();

            //  Begin SCH Loop
            var schLoop = new Loop_SCH_850();

            schLoop.SCH = new SCH();
            schLoop.SCH.Quantity_01 = "25";
            schLoop.SCH.UnitorBasisforMeasurementCode_02 = "EA";
            schLoop.SCH.DateTimeQualifier_05 = "106";
            schLoop.SCH.Date_06 = "20250615";

            //  End SCH Loop
            pO1Loop.SCHLoop.Add(schLoop);

            //  End PO1 Loop
            result.PO1Loop.Add(pO1Loop);

            //  Begin CTT Loop
            result.CTTLoop = new Loop_CTT_850();

            result.CTTLoop.CTT = new CTT();
            result.CTTLoop.CTT.NumberofLineItems_01 = "1";

            result.CTTLoop.AMT = new AMT();
            result.CTTLoop.AMT.AmountQualifierCode_01 = "TT";
            result.CTTLoop.AMT.MonetaryAmount_02 = "900";

            //  End CTT Loop

            return result;
        }
    }
}
