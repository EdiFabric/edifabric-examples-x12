using EdiFabric.Framework.Readers;
using EdiFabric.Framework.Writers;
using EdiFabric.Templates.Hipaa5010;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Examples.X12.Common;
using System;

namespace EdiFabric.Examples.X12.T820HIX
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
        /// Read Payment Order
        /// </summary>
        static void Read()
        {
            var ediStream = File.OpenRead(Directory.GetCurrentDirectory() + Config.TestFilesPath + @"\Hipaa\PaymentOrderRemittanceAdvice.txt");

            List<IEdiItem> ediItems;
            using (var ediReader = new X12Reader(ediStream, "EdiFabric.Examples.X12.Templates"))
                ediItems = ediReader.ReadToEnd().ToList();

            var transactions = ediItems.OfType<TS820HIX>();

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
        /// Write Payment Order
        /// </summary>
        static void Write()
        {
            var transaction = PaymentOrderRemittanceAdvice("1");

            using (var stream = new MemoryStream())
            {
                using (var writer = new X12Writer(stream))
                {
                    writer.Write(SegmentBuilders.BuildIsa("1"));
                    writer.Write(SegmentBuilders.BuildGs("1", "SENDER1", "RECEIVER1", "005010X306"));
                    writer.Write(transaction);
                }

                var ediString = stream.LoadToString();
            }
        }

        /// <summary>
        /// Build payment order remittance advice.
        /// </summary>
        static TS820HIX PaymentOrderRemittanceAdvice(string controlNumber)
        {
            var result = new TS820HIX();

            result.ST = new ST();
            result.ST.TransactionSetIdentifierCode_01 = "820";
            result.ST.TransactionSetControlNumber_02 = controlNumber.PadLeft(9, '0');
            result.ST.ImplementationConventionPreference_03 = "005010X306";

            result.BPR_FinancialInformation = new BPR_FinancialInformation_3();
            result.BPR_FinancialInformation.TransactionHandlingCode_01 = "T";
            result.BPR_FinancialInformation.TotalPremiumPaymentAmount_02 = "220";
            result.BPR_FinancialInformation.CreditorDebitFlagCode_03 = "C";
            result.BPR_FinancialInformation.PaymentMethodCode_04 = "ACH";
            result.BPR_FinancialInformation.PaymentFormatCode_05 = "CCP";
            result.BPR_FinancialInformation.DepositoryFinancialInstitutionDFIIdentificationNumberQualifier_12 = "01";
            result.BPR_FinancialInformation.ReceivingDepositoryFinancialInstitutionDFIIdentifier_13 = "366350909";
            result.BPR_FinancialInformation.AccountNumberQualifier_14 = "DA";
            result.BPR_FinancialInformation.ReceiverBankAccountNumber_15 = "64949";
            result.BPR_FinancialInformation.CheckIssueorEFTEffectiveDate_16 = "20250604";

            result.TRN_ReassociationTraceNumber = new TRN_ReassociationTraceNumber_2();
            result.TRN_ReassociationTraceNumber.TraceTypeCode_01 = "3";
            result.TRN_ReassociationTraceNumber.CurrentTransactionTraceNumber_02 = "63108";

            result.REF_ExchangeAssignedQualifiedHealthPlanIdentifier = new REF_ExchangeAssignedQualifiedHealthPlanIdentifier();
            result.REF_ExchangeAssignedQualifiedHealthPlanIdentifier.ReferenceIdentificationQualifier_01 = "38";
            result.REF_ExchangeAssignedQualifiedHealthPlanIdentifier.MemberGrouporPolicyNumber_02 = "729656";

            result.REF_IssuerAssignedQualifiedHealthPlanIdentifier = new REF_IssuerAssignedQualifiedHealthPlanIdentifier();
            result.REF_IssuerAssignedQualifiedHealthPlanIdentifier.ReferenceIdentificationQualifier_01 = "TV";
            result.REF_IssuerAssignedQualifiedHealthPlanIdentifier.MemberGrouporPolicyNumber_02 = "67734512";

            //  Begin 1000A Loop
            result.Loop1000A = new Loop_1000A_820HIX();

            result.Loop1000A.N1_PayeeName = new N1_PayeeName();
            result.Loop1000A.N1_PayeeName.EntityIdentifierCode_01 = "PE";
            result.Loop1000A.N1_PayeeName.PremiumPayerName_02 = "CEDAR MUTUAL INSURANCE";
            result.Loop1000A.N1_PayeeName.IdentificationCodeQualifier_03 = "FI";
            result.Loop1000A.N1_PayeeName.IntermediaryBankIdentifier_04 = "399288245";

            //  End 1000A Loop

            //  Begin 1000B Loop
            result.Loop1000B = new Loop_1000B_820HIX();

            result.Loop1000B.N1_PayersName = new N1_PayersName();
            result.Loop1000B.N1_PayersName.EntityIdentifierCode_01 = "RM";
            result.Loop1000B.N1_PayersName.PremiumPayerName_02 = "STATE HEALTH EXCHANGE";
            result.Loop1000B.N1_PayersName.IdentificationCodeQualifier_03 = "58";
            result.Loop1000B.N1_PayersName.IntermediaryBankIdentifier_04 = "804SFU";

            //  End 1000B Loop

            //  Repeating 2000 Loops
            result.Loop2000 = new List<Loop_2000_820HIX>();

            //  Begin 2000 Loop 1
            var loop20001 = new Loop_2000_820HIX();

            loop20001.ENT_RemittanceInformation = new ENT_RemittanceInformation();
            loop20001.ENT_RemittanceInformation.AssignedNumber_01 = "1";

            //  Begin 2100 Loop
            loop20001.Loop2100 = new Loop_2100_820HIX();

            loop20001.Loop2100.NM1_IndividualName = new NM1_IndividualName_2();
            loop20001.Loop2100.NM1_IndividualName.EntityIdentifierCode_01 = "IL";
            loop20001.Loop2100.NM1_IndividualName.EntityTypeQualifier_02 = "1";
            loop20001.Loop2100.NM1_IndividualName.ResponseContactLastorOrganizationName_03 = "OKAFOR";
            loop20001.Loop2100.NM1_IndividualName.ResponseContactFirstName_04 = "SAMUEL";
            loop20001.Loop2100.NM1_IndividualName.IdentificationCodeQualifier_08 = "C1";
            loop20001.Loop2100.NM1_IndividualName.ResponseContactIdentifier_09 = "639973";

            loop20001.Loop2100.REF_ExchangeAssignedPolicyIdentifier = new REF_ExchangeAssignedPolicyIdentifier();
            loop20001.Loop2100.REF_ExchangeAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "POL";
            loop20001.Loop2100.REF_ExchangeAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "7435030";

            loop20001.Loop2100.REF_IssuerAssignedPolicyIdentifier = new REF_IssuerAssignedPolicyIdentifier();
            loop20001.Loop2100.REF_IssuerAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "AZ";
            loop20001.Loop2100.REF_IssuerAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "67734512";

            loop20001.Loop2100.REF_IssuerAssignedSubscriberIdentifier = new REF_IssuerAssignedSubscriberIdentifier();
            loop20001.Loop2100.REF_IssuerAssignedSubscriberIdentifier.ReferenceIdentificationQualifier_01 = "0F";
            loop20001.Loop2100.REF_IssuerAssignedSubscriberIdentifier.MemberGrouporPolicyNumber_02 = "258565";

            //  End 2100 Loop

            //  Begin 2300 Loops
            loop20001.Loop2300 = new List<Loop_2300_820HIX>();

            //  Begin 2300 Loop 1
            var loop23001 = new Loop_2300_820HIX();

            loop23001.RMR_RemittanceDetail = new RMR_RemittanceDetail();
            loop23001.RMR_RemittanceDetail.ReferenceIdentificationQualifier_01 = "ZZ";
            loop23001.RMR_RemittanceDetail.InsuranceRemittanceReferenceNumber_02 = "APTC";
            loop23001.RMR_RemittanceDetail.DetailPremiumPaymentAmount_04 = "35";

            loop23001.DTM_IndividualCoveragePeriod = new DTM_IndividualCoveragePeriod_2();
            loop23001.DTM_IndividualCoveragePeriod.DateTimeQualifier_01 = "582";
            loop23001.DTM_IndividualCoveragePeriod.DateTimePeriodFormatQualifier_05 = "RD8";
            loop23001.DTM_IndividualCoveragePeriod.DateTimePeriod_06 = "20230501-20250531";

            //  End 2300 Loop 1
            loop20001.Loop2300.Add(loop23001);

            //  End 2300 Loops

            //  End 2000 Loop 1
            result.Loop2000.Add(loop20001);

            //  Begin 2000 Loop 2
            var loop20002 = new Loop_2000_820HIX();

            loop20002.ENT_RemittanceInformation = new ENT_RemittanceInformation();
            loop20002.ENT_RemittanceInformation.AssignedNumber_01 = "2";

            //  Begin 2100 Loop
            loop20002.Loop2100 = new Loop_2100_820HIX();

            loop20002.Loop2100.NM1_IndividualName = new NM1_IndividualName_2();
            loop20002.Loop2100.NM1_IndividualName.EntityIdentifierCode_01 = "IL";
            loop20002.Loop2100.NM1_IndividualName.EntityTypeQualifier_02 = "1";
            loop20002.Loop2100.NM1_IndividualName.ResponseContactLastorOrganizationName_03 = "LINDQVIST";
            loop20002.Loop2100.NM1_IndividualName.ResponseContactFirstName_04 = "NORA";
            loop20002.Loop2100.NM1_IndividualName.IdentificationCodeQualifier_08 = "C1";
            loop20002.Loop2100.NM1_IndividualName.ResponseContactIdentifier_09 = "884592";

            loop20002.Loop2100.REF_ExchangeAssignedPolicyIdentifier = new REF_ExchangeAssignedPolicyIdentifier();
            loop20002.Loop2100.REF_ExchangeAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "POL";
            loop20002.Loop2100.REF_ExchangeAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "6226902";

            loop20002.Loop2100.REF_IssuerAssignedPolicyIdentifier = new REF_IssuerAssignedPolicyIdentifier();
            loop20002.Loop2100.REF_IssuerAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "AZ";
            loop20002.Loop2100.REF_IssuerAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "84485184";

            loop20002.Loop2100.REF_IssuerAssignedSubscriberIdentifier = new REF_IssuerAssignedSubscriberIdentifier();
            loop20002.Loop2100.REF_IssuerAssignedSubscriberIdentifier.ReferenceIdentificationQualifier_01 = "0F";
            loop20002.Loop2100.REF_IssuerAssignedSubscriberIdentifier.MemberGrouporPolicyNumber_02 = "506273";

            //  End 2100 Loop

            //  Begin 2300 Loops
            loop20002.Loop2300 = new List<Loop_2300_820HIX>();

            //  Begin 2300 Loop 1
            var loop23002 = new Loop_2300_820HIX();

            loop23002.RMR_RemittanceDetail = new RMR_RemittanceDetail();
            loop23002.RMR_RemittanceDetail.ReferenceIdentificationQualifier_01 = "ZZ";
            loop23002.RMR_RemittanceDetail.InsuranceRemittanceReferenceNumber_02 = "APTC";
            loop23002.RMR_RemittanceDetail.DetailPremiumPaymentAmount_04 = "35";

            loop23002.DTM_IndividualCoveragePeriod = new DTM_IndividualCoveragePeriod_2();
            loop23002.DTM_IndividualCoveragePeriod.DateTimeQualifier_01 = "582";
            loop23002.DTM_IndividualCoveragePeriod.DateTimePeriodFormatQualifier_05 = "RD8";
            loop23002.DTM_IndividualCoveragePeriod.DateTimePeriod_06 = "20230501-20250531";

            //  End 2300 Loop 1
            loop20002.Loop2300.Add(loop23002);

            //  End 2300 Loops

            //  End 2000 Loop 2
            result.Loop2000.Add(loop20002);

            //  Begin 2000 Loop 3
            var loop20003 = new Loop_2000_820HIX();

            loop20003.ENT_RemittanceInformation = new ENT_RemittanceInformation();
            loop20003.ENT_RemittanceInformation.AssignedNumber_01 = "3";

            //  Begin 2100 Loop
            loop20003.Loop2100 = new Loop_2100_820HIX();

            loop20003.Loop2100.NM1_IndividualName = new NM1_IndividualName_2();
            loop20003.Loop2100.NM1_IndividualName.EntityIdentifierCode_01 = "IL";
            loop20003.Loop2100.NM1_IndividualName.EntityTypeQualifier_02 = "1";
            loop20003.Loop2100.NM1_IndividualName.ResponseContactLastorOrganizationName_03 = "CASTILLO";
            loop20003.Loop2100.NM1_IndividualName.ResponseContactFirstName_04 = "LUCIA";
            loop20003.Loop2100.NM1_IndividualName.IdentificationCodeQualifier_08 = "C1";
            loop20003.Loop2100.NM1_IndividualName.ResponseContactIdentifier_09 = "685405";

            loop20003.Loop2100.REF_ExchangeAssignedPolicyIdentifier = new REF_ExchangeAssignedPolicyIdentifier();
            loop20003.Loop2100.REF_ExchangeAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "POL";
            loop20003.Loop2100.REF_ExchangeAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "4104206";

            loop20003.Loop2100.REF_IssuerAssignedPolicyIdentifier = new REF_IssuerAssignedPolicyIdentifier();
            loop20003.Loop2100.REF_IssuerAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "AZ";
            loop20003.Loop2100.REF_IssuerAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "94609581";

            loop20003.Loop2100.REF_IssuerAssignedSubscriberIdentifier = new REF_IssuerAssignedSubscriberIdentifier();
            loop20003.Loop2100.REF_IssuerAssignedSubscriberIdentifier.ReferenceIdentificationQualifier_01 = "0F";
            loop20003.Loop2100.REF_IssuerAssignedSubscriberIdentifier.MemberGrouporPolicyNumber_02 = "669334";

            //  End 2100 Loop

            //  Begin 2300 Loops
            loop20003.Loop2300 = new List<Loop_2300_820HIX>();

            //  Begin 2300 Loop 1
            var loop23003 = new Loop_2300_820HIX();

            loop23003.RMR_RemittanceDetail = new RMR_RemittanceDetail();
            loop23003.RMR_RemittanceDetail.ReferenceIdentificationQualifier_01 = "ZZ";
            loop23003.RMR_RemittanceDetail.InsuranceRemittanceReferenceNumber_02 = "APTC";
            loop23003.RMR_RemittanceDetail.DetailPremiumPaymentAmount_04 = "-350";

            loop23003.DTM_IndividualCoveragePeriod = new DTM_IndividualCoveragePeriod_2();
            loop23003.DTM_IndividualCoveragePeriod.DateTimeQualifier_01 = "582";
            loop23003.DTM_IndividualCoveragePeriod.DateTimePeriodFormatQualifier_05 = "RD8";
            loop23003.DTM_IndividualCoveragePeriod.DateTimePeriod_06 = "20250101-20250331";

            //  End 2300 Loop 1
            loop20003.Loop2300.Add(loop23003);

            //  End 2300 Loops

            //  End 2000 Loop 3
            result.Loop2000.Add(loop20003);

            //  Begin 2000 Loop 4
            var loop20004 = new Loop_2000_820HIX();

            loop20004.ENT_RemittanceInformation = new ENT_RemittanceInformation();
            loop20004.ENT_RemittanceInformation.AssignedNumber_01 = "4";

            //  Begin 2100 Loop
            loop20004.Loop2100 = new Loop_2100_820HIX();

            loop20004.Loop2100.NM1_IndividualName = new NM1_IndividualName_2();
            loop20004.Loop2100.NM1_IndividualName.EntityIdentifierCode_01 = "IL";
            loop20004.Loop2100.NM1_IndividualName.EntityTypeQualifier_02 = "1";
            loop20004.Loop2100.NM1_IndividualName.ResponseContactLastorOrganizationName_03 = "BRENNAN";
            loop20004.Loop2100.NM1_IndividualName.ResponseContactFirstName_04 = "IRIS";
            loop20004.Loop2100.NM1_IndividualName.IdentificationCodeQualifier_08 = "C1";
            loop20004.Loop2100.NM1_IndividualName.ResponseContactIdentifier_09 = "315735";

            loop20004.Loop2100.REF_ExchangeAssignedPolicyIdentifier = new REF_ExchangeAssignedPolicyIdentifier();
            loop20004.Loop2100.REF_ExchangeAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "POL";
            loop20004.Loop2100.REF_ExchangeAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "9625868";

            loop20004.Loop2100.REF_IssuerAssignedPolicyIdentifier = new REF_IssuerAssignedPolicyIdentifier();
            loop20004.Loop2100.REF_IssuerAssignedPolicyIdentifier.ReferenceIdentificationQualifier_01 = "AZ";
            loop20004.Loop2100.REF_IssuerAssignedPolicyIdentifier.MemberGrouporPolicyNumber_02 = "89643916";

            //  End 2100 Loop

            //  Begin 2300 Loops
            loop20004.Loop2300 = new List<Loop_2300_820HIX>();

            //  Begin 2300 Loop 1
            var loop23004 = new Loop_2300_820HIX();

            loop23004.RMR_RemittanceDetail = new RMR_RemittanceDetail();
            loop23004.RMR_RemittanceDetail.ReferenceIdentificationQualifier_01 = "ZZ";
            loop23004.RMR_RemittanceDetail.InsuranceRemittanceReferenceNumber_02 = "APTC";
            loop23004.RMR_RemittanceDetail.DetailPremiumPaymentAmount_04 = "450";

            loop23004.DTM_IndividualCoveragePeriod = new DTM_IndividualCoveragePeriod_2();
            loop23004.DTM_IndividualCoveragePeriod.DateTimeQualifier_01 = "582";
            loop23004.DTM_IndividualCoveragePeriod.DateTimePeriodFormatQualifier_05 = "RD8";
            loop23004.DTM_IndividualCoveragePeriod.DateTimePeriod_06 = "20250501-20250531";

            //  End 2300 Loop 1
            loop20004.Loop2300.Add(loop23004);

            //  Begin 2300 Loop 2
            var loop23005 = new Loop_2300_820HIX();

            loop23005.RMR_RemittanceDetail = new RMR_RemittanceDetail();
            loop23005.RMR_RemittanceDetail.ReferenceIdentificationQualifier_01 = "ZZ";
            loop23005.RMR_RemittanceDetail.InsuranceRemittanceReferenceNumber_02 = "CSR";
            loop23005.RMR_RemittanceDetail.DetailPremiumPaymentAmount_04 = "50";

            loop23005.DTM_IndividualCoveragePeriod = new DTM_IndividualCoveragePeriod_2();
            loop23005.DTM_IndividualCoveragePeriod.DateTimeQualifier_01 = "582";
            loop23005.DTM_IndividualCoveragePeriod.DateTimePeriodFormatQualifier_05 = "RD8";
            loop23005.DTM_IndividualCoveragePeriod.DateTimePeriod_06 = "20250501-20250531";

            //  End 2300 Loop 2
            loop20004.Loop2300.Add(loop23005);

            //  End 2300 Loops

            //  End 2000 Loop 3
            result.Loop2000.Add(loop20004);

            return result;
        }
    }
}
