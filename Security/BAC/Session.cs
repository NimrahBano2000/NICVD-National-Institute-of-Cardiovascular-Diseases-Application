//**************************************************************************************
//'*
//'*      Class Name         :    Session 
//'*      Class Description  :    Provides the Windows based Customized Session Functionality
//'*      Task Owned By      :    Faisal Shabbir
//'*      Creation Date      :    8/26/2004 12:00:00 AM
//'**************************************************************************************
using System.Collections;
using System;
using System.Data;
using System.IO;

namespace Security
{
    public class Session
    {
        //Declaring Class Properties
        private static Session objSession;
        private static bool blCreated;
        private static bool blCreatedHR;
        public static int nApplicationID;
        //Declaring an Employee Object
        //private static Employee m_objEmployee;
        private MasterUserCreation  m_objUser = new MasterUserCreation();
        private ApplicationBLL m_objApplicationBLL = new ApplicationBLL();
        //Private Shared m_objHelperCusomerLedger As HelperCusomerLedger
        private static Hashtable m_htAppSettings;


      

        public MasterUserCreation MasterUserCreation
        {
            get
            {
                return m_objUser;
            }
        }
        public ApplicationBLL ApplicationBLL
        {
            get
            {
                return m_objApplicationBLL;
            }
        }
        //Public ReadOnly Property HelperCusomerLedger() As HelperCusomerLedger
        //    Get
        //        HelperCusomerLedger = Me.m_objHelperCusomerLedger
        //    End Get
        //End Property

        //************************************************************************
        //This Function is responsible for Creating the Session for a New Employee
        //or returning the Current Session Employee
        //***********************************************************************
        public static Session getObject(MasterUserCreation objUser)
        {
            try
            {
                //If the User Login does not previously Exist for a new User
                if (blCreated == false & objUser != null)
                {

                    objSession = new Session();

                    //Saving the Reference of the User Object
                    objSession.m_objUser = objUser;

                    //Setting the User Object Created Status
                    blCreated = true;

                    return objSession;
                }
                else
                {
                    return objSession;
                }
            }
            catch (Exception )
            {
                ////TKC.ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmLogin", //TKC.ExceptionProcessor.MethodType.OutType);
                return objSession;
            }
        }
        public static Session getApplicationObject(ApplicationBLL objApplication)
        {
            try
            {
                //If the Employee Login does not previously Exist for a new Employee
                if (blCreated == false & objApplication != null)
                {

                    objSession = new Session();

                    //Saving the Reference of the Employee Object
                    objSession.m_objApplicationBLL = objApplication;

                    //Setting the Employee Object Created Status
                    blCreated = true;

                    return objSession;
                }
                else
                {
                    return objSession;
                }
            }
            catch (Exception )
            {
              //  //TKC.ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmLogin", //TKC.ExceptionProcessor.MethodType.OutType);
                return objSession;
            }
        }

        //************************************************************************
        //This Function is responsible for Creating the Session for a New HelperCusomerLedger
        //or returning the Current Session Account
        //***********************************************************************
        //Public Shared Function getObjectHCL(ByVal objHR As HelperCusomerLedger) As Session

        //    'If the Employee Login does not previously Exist for a new Employee
        //    'If  blCreatedHR = False And Not objHR Is Nothing Then
        //    If Not objHR Is Nothing Then

        //        objSession = New Session

        //        'Saving the Reference of the Employee Object
        //        objSession.m_objHelperCusomerLedger = objHR

        //        'Setting the Helper Customer Ledger 
        //        blCreatedHR = True

        //        Return objSession
        //    Else
        //        Return objSession
        //    End If

        //End Function

        //***************************************************************************************
        //This Function is responsible for Ending the Session of Current Session Employee
        //**************************************************************************************
        public static bool EndSession()
        {
            if (objSession != null)
            {
                //Setting the References
                objSession.m_objUser = new MasterUserCreation() ;
                objSession.m_objApplicationBLL = null;
                //objSession.m_objHelperCusomerLedger = Nothing
                objSession = null;

                //Setting the Created Status to False
                blCreated = false;
                blCreatedHR = false;
            }
            return true;

        }
        public static int GetApplicationID()
        {
            //DataSet ds = new DataSet();
            //FileStream fs = new FileStream(System.Windows.Forms.Application.StartupPath+"\\ConnectionString.xml", FileMode.Open, FileAccess.Read);
            //StreamReader reader = new StreamReader(fs);
            //ds.ReadXml(reader);
            //fs.Close();
            //DataTable dtConn = ds.Tables[0];
            //DataRow[] drArr = dtConn.Select("Name = 'ApplicationID'");
            //if (drArr.Length > 0)
            //    return int.Parse(drArr[0]["ConnectionString"].ToString());
            //else
            //    return 0;
            return Security.Session.nApplicationID;
        }

    }

}