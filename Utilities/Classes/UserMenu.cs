using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Configuration;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;
// For RegistryKey
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using Telerik.WinControls.UI;
using Telerik.WinControls.Drawing;
using System.Windows.Forms.VisualStyles;

namespace Utilities
{

    public static class UserMenu
    {

        public static int Encrypt_Decrypt =201;
        public static int RolesinMenu = 202;
        public static int MasterRoles = 203;
        public static int RoleAssignment = 204;
        public static int UserwiseMenu = 205;
        public static int RightsRolesReport = 208;
        public static int RightsMasterCountry = 218;
        public static int RightsMasterProvince = 219;
        public static int RightsMasterItemCategories = 220;
        public static int RightsMasterCity = 221;
        public static int RightsMasterArea = 222;

        public static int RightsMasterReligion = 223;
        public static int RightsMasterMaritalStatus = 224;
        public static int RightsMasterOccupation = 225;
        public static int RightsMasterCompany = 226;

        public static int RightsMasterDisability = 227;
        public static int RightsMasterFacility = 228;
        public static int RightsMasterGender = 29;
        public static int RightsMasterRelation = 230;
        public static int RightsMasterTitle = 231;

        public static int RightsMasterBuilding = 232;
        public static int RightsMasterFloor = 233;
        public static int RightsMasterWard = 234;
        public static int RightsMasterBed = 235;
        
        public static int RightsMasterLocation = 236;
        public static int MasterUnitOfMeasure = 237;
        public static int PatientRegistration = 238;
        public static int AccountReceivables = 239;
        public static int MasterTaxonomy = 240;
        public static int ItemCodeFormation = 241;
        public static int Consultant = 242;
        public static int Service = 243;
        public static int ChargeMaster = 244;

        public static int MasterAR = 239;
        public static int ItemCodeMapping = 241;
        public static int MasterAP = 245;
        public static int MasterItem = 246;
        public static int ItemRequisition = 246;
        public static int MasterAppointment = 247;
        public static int ERWorklist = 249;
        public static int ItemHODApproval = 250;
        public static int Receipts = 251;
        public static int ItemAuditApproval = 252;
        public static int AuditGRNInspection = 253;
        public static int MasterWorkOrderType = 254;
        public static int WorkOrderRequest = 255;
        public static int ECHOWorklist = 256;
        public static int ECGWorklist = 257;
        public static int WorkOrder = 258;
        public static int WorkOrderAuditApproval = 259;
        public static int WorkOrderHODApproval = 260;
        public static int WorkOrderCOOApproval = 261;
        public static int PatientAppointment = 262;
        public static int ConsultDepartmentItemReq = 263;

        public static int RadiologyWorklist = 264;
        public static int LaboratoryWorklist = 265;
        public static int OPDWorklist = 266;
        // public static int Objective = 272;


        public static int WorkOrderWorkList = 267;
        public static int ConsultDepartmentWorkOrder = 268;
        public static int PurchaseOrder = 269;
        public static int PurchaseRequisition = 270;

        public static int PendingRequisitions = 271;
        public static int Objective = 272;

        

        public static int ReferStoreORPurchase = 274;
        public static int InternalTransferNote = 275;
        public static int PurchaseHeadApproval = 276;
        public static int PRforWorkorder = 277;
        public static int AuditPRApproval = 278;
        public static int PurchaseCommitteePRApproval = 279;
        public static int CFOPRAPPROVAL = 281;

        public static int Paramater = 281;
        public static int TestBinding = 282;


        public static int SampleReceived = 284;
        public static int OPDConsultantWiseReport = 286;
        public static int CashCollectionReport = 287;
        public static int TransThoracic = 288;
        public static int FetalEcho = 289;

        public static int EDPRApproval = 280;
        public static int GRN = 283;
        public static int PostGRNStore = 285;
        public static int PostITNDept = 290;
        public static int GenericCategory = 291;
        public static int PharmacyWorklist = 292;
        public static int LabResult = 293;
        public static int TechnologistBiochemistryWorklist = 294;
        public static int ConsultantBiochemistryWorklist = 295;
        public static int TestTracking = 296;
        public static int MicrobiologyLabResult = 297;
        public static int TechnologistHaematologyWorklist = 298;
        public static int ConsultantHaematologyWorklist = 299;
        public static int TechnologistMicrobiologyWorklist = 300;
        public static int ConsultantMicrobiologyWorklist = 301;
        public static int TechnologistSerologyWorklist = 302;
        public static int ConsultantSerologyWorklist = 303;
        public static int TechnologistParasitologyWorklist = 304;
        public static int ConsultantParasitologyWorklist = 305;
        public static int TechnologistBloodCoaglationWorklist = 306;
        public static int ConsultantBloodCoaglationWorklist = 307;
        public static int AdultEcho = 313;
        public static int StockAdjustment = 314;

        public static int WorkOrderJobDoneMaintainanceList = 315;
        public static int WorkOrderJobDoneList = 316;
        public static int WorkOrderBillOfQuantity = 317;
        public static int WorkOrderPurchaseHeadApproval = 318;
        public static int WorkOrderPurchaseReqCFOApproval = 319;
        public static int WorkOrderPurchaseReqEDApproval = 320;
        public static int GenerateLabBarcode = 321;
        public static int ChangePassword = 322;
        public static int BillingSupplier = 323;
        public static int ERWorklistArchive = 324;
        public static int OPDWorklistArchive = 325;
        public static int EncounterArchive = 326;
        public static int Bincard = 328;
        public static int DbCrMemo = 329;
        public static int CompanyBilling = 330;
        //public static int Receipts = 251;
        //public static int PharmacyWorklist = 292;
        public static int ChartOfAccounts = 333;
        public static int PatientAdmission = 332;
        public static int PositionRequired = 345;
        public static int InventorybyGeneric = 346;
        public static int AdmissionWorklist = 347;

        public static int AuditPositionApproval = 348;
        public static int COOPositionApproval = 349;
        public static int CFOPositionApproval = 350;
        public static int EDPositionApproval = 351;
        public static int HRHODPositionApproval = 352;
        public static int HRAdvertisements = 353;

        public static int DirectGRN = 354;
        public static int CandidateRegister = 355;
        public static int OTBooking = 356;
        public static int CandidateEvaluation = 357;
        public static int InterviewEvaluation = 358;
        public static int DeathCertificate = 359;
        public static int PatientConsumption = 360;
        public static int Triage = 361;
        public static int BedOccupancy = 362;
        public static int StockReport = 363;
        public static int PharmacyInvoice = 365;
        public static int PatientBilling = 366;
        public static int labResultView = 367;
        public static int labMircoResultView = 368;

        public static int DischargeReport = 370;
        public static int ExecutiveReport = 371;
        public static int FinanceReport = 374;
        public static int CashReceivedWorklist = 375;
        public static int ServiceStatsReport = 378;
        public static int PRStatusReport = 380;
        public static int POStatusReport = 381;
        public static int BedTransfer = 383;
        public static int IPDPatientList = 384;
        public static int PharmacyRefund = 385;
        public static int ProcBookingReport = 386 ;
        public static int ERDischargeSummary = 388;
        public static int PatientInformation = 389;
        public static int ReAdmit = 390;

        public static int GRNRegister = 391;
        public static int ITNRegister = 392;
        public static int PORegister = 393;
        public static int WORegister = 429;
        public static int IDTRegister = 394;
        public static int ItemReqRegister = 395;
        public static int PRRegister = 396;

        public static int HODLabWorklist = 397;
        public static int HODMicrobiologyLabWorklist = 398;

        public static int ItemForecasting = 399;

        public static int RefillPharmacyWorklist = 403;
        public static int ReqApprovalStatus = 404;
        public static int PharmacySalesReport = 406;
        public static int StockAdjReport = 407;
        public static int ItemPricing = 408;
        public static int DieticianWorklist = 409;
        public static int DeptWiseStock = 410;
        public static int LabRegister = 412;
        public static int PendingPO = 415;
        public static int LabTestList = 416;
        public static int DirectGRNReversal = 418;
        public static int ReorderLevelReport = 419;
        public static int ChqWritingRegister = 420;
        public static int PendingItemReqReport = 421;

        public static int TriagePatientList = 423;
        public static int SupWiseItemPricing = 424;
        public static int DSEnTSE = 426;
        public static int ETT = 427;
        public static int PayableAgingRegister = 428;

        public static int BSE = 431;
        public static int GatePass = 434;
        public static int ReturnGatePass = 435;
        public static int GatePassRegister = 436;
        public static int ReturnGatePassRegister = 437;

        public static int RefferedRequisition = 439;

        public static int GPHODApproval = 441;
        public static int GPStoreApproval = 442;
        public static int GPAdminApproval = 443;
        public static int GPAuditApproval = 444;
        public static int GPSecurityApproval = 445;

        public static int ReqItemStatus = 446;

        public static int ServiceWiseChargesReport = 448;

        public static int RGPHODApproval = 450;
        public static int RGPStoreApproval = 451;
        public static int RGPAdminApproval = 452;
        public static int RGPAuditApproval = 453;
        public static int VendorListReport = 455;
        public static int VendorLedgerReport = 456;
        public static int AccountLedgerReport = 457;
        public static int ItemListReport = 458;
        public static int BillRegisterReport = 459;


        public static int LoanManagement = 460;
        public static int Leaves = 461;

    }
}

