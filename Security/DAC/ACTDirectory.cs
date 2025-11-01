using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using XCrypt;
using System.Configuration;
namespace Security
{
   public class ACTDirectory
    {
        private string m_NewKey = "";
        private string m_Key = "";
        private const string m_InternalKey = "1234567891123456";
        XCryptEngine xe = new XCryptEngine();
        DirectoryEntry Obj_de;
        DirectorySearcher obj_dsearch;
        string Path; // "LDAP://NICVD.COM";
        string UserName; //"Soft.test"
        string Password; // "nicvd@123"
       // string Domain; // "LDAP://";
        public  ACTDirectory() 
        {
            Reterieve_DirectoryObject();
            AuthenticateUser();
        }


        /// <summary>
        /// This method will encrypt the provided string and return encrypted string
        /// </summary>
        /// <param name="a_String"></param>
        /// <returns></returns>
        public string Encrypt(string a_String)
        {
            xe.InitializeEngine(XCryptEngine.AlgorithmType.TripleDES);
            xe.Key = m_Key;
            return xe.Encrypt(a_String);
        }


        /// <summary>
        /// This method will Decrypt the provided encrypted string and return decrypted string
        /// </summary>
        /// <param name="a_String"></param>
        /// <returns></returns>
        public string Decrypt(string a_String)
        {
            xe.InitializeEngine(XCryptEngine.AlgorithmType.TripleDES);
            xe.Key = m_Key;
            return xe.Decrypt(a_String);
        }

        public DirectoryEntry Reterieve_DirectoryObject(string Domain)
        {
            Domain = Decrypt(ConfigurationSettings.AppSettings.Get("Domain").ToString());
            UserName = Decrypt(ConfigurationSettings.AppSettings.Get("UserName").ToString());
            Password = Decrypt(ConfigurationSettings.AppSettings.Get("Password").ToString());
            Obj_de = new DirectoryEntry(Path, UserName, Password, AuthenticationTypes.Secure);
            return Obj_de;
        }
        private DirectoryEntry Reterieve_DirectoryObject()
        {
            Path = Decrypt(ConfigurationSettings.AppSettings.Get("Path").ToString());
            UserName = Decrypt(ConfigurationSettings.AppSettings.Get("UserName").ToString());
            Password = Decrypt(ConfigurationSettings.AppSettings.Get("Password").ToString());
            Obj_de = new DirectoryEntry(Path,UserName ,Password , AuthenticationTypes.Secure);
            return Obj_de;
        }

        private bool AuthenticateUser()
        {
            return true;
            //bool result = false;
            //try
            //{

            //    obj_dsearch = new DirectorySearcher(Obj_de);
            //    SearchResult _sResult = null;
            //    _sResult = obj_dsearch.FindOne();
            //    result = true;
            //}
            //catch
            //{
            //    result = false;
            //}
            //return result;
        }

        public bool ValidateUser(string userName)
        {


            SearchResult sr;

            // Build User Searcher
            // obj_dsearch = BuildUserSearcher(Obj_de);
            obj_dsearch = new DirectorySearcher(Obj_de);
            // Set the filter to look for a specific user
            obj_dsearch.Filter = "(&(objectCategory=User)(objectClass=person)(SamAccountName=" + userName + "))";
            // DS.Filter = "(&(objectCategory=User)(objectClass=person))";

            sr = obj_dsearch.FindOne();

            if (sr != null)
            {
                
                if (sr.Properties["userAccountControl"][0].ToString().Equals("514") || sr.Properties["userAccountControl"][0].ToString().Equals("66050"))

                    return false;
                else
                    return true;
            }

            else
            {
                
                return false;
            }

            //foreach (SearchResult srs in sr)
            //{
            //    Using the index zero(0) is required!
            //  MessageBox.Show(srs.Properties["name"][0].ToString());
            //}
        }
        public bool ValidateUser(string userName, out string Description)
        {


            SearchResult sr;

            // Build User Searcher
           // obj_dsearch = BuildUserSearcher(Obj_de);
            obj_dsearch = new DirectorySearcher(Obj_de);
            // Set the filter to look for a specific user
            obj_dsearch.Filter = "(&(objectCategory=User)(objectClass=person)(SamAccountName=" + userName + "))";
            // DS.Filter = "(&(objectCategory=User)(objectClass=person))";
            
            sr = obj_dsearch.FindOne();

            if (sr != null)
            {
                Description = sr.Properties["description"][0].ToString();
                if (sr.Properties["userAccountControl"][0].ToString().Equals("514") || sr.Properties["userAccountControl"][0].ToString().Equals("66050"))

                    return false;
                else
                    return true;
            }

            else
            {
                Description = string.Empty;
                return false;
            }

            //foreach (SearchResult srs in sr)
            //{
            //    Using the index zero(0) is required!
            //  MessageBox.Show(srs.Properties["name"][0].ToString());
            //}
        }

        public bool ValidateUser(DirectoryEntry Objde, string userName, out string Description)
        {
            Description = "User Exists";
            return true;

            SearchResult sr;

            // Build User Searcher
            // obj_dsearch = BuildUserSearcher(Objde);
            obj_dsearch = new DirectorySearcher(Objde);
            // Set the filter to look for a specific user
            obj_dsearch.Filter = "(&(objectCategory=User)(objectClass=person)(SamAccountName=" + userName + "))";
            // DS.Filter = "(&(objectCategory=User)(objectClass=person))";

            sr = obj_dsearch.FindOne();

            if (sr != null)
            {
                
                    if (sr.Properties["userAccountControl"][0].ToString().Equals("514") || sr.Properties["userAccountControl"][0].ToString().Equals("66050"))
                    {
                        Description = sr.Properties["description"][0].ToString() + Environment.NewLine + "(Account Disabled)";
                        return false;
                    }
                    else
                    {
                        Description = sr.Properties["description"][0].ToString();
                        return true;
                    }
                
            }

            else
            {
                Description = "Login Name not exist !!" + Environment.NewLine + "Contact to relevent department." ;
                //Description = "Login Name not exist in Software !!";
                return false;
            }

            //foreach (SearchResult srs in sr)
            //{
            //    Using the index zero(0) is required!
            //  MessageBox.Show(srs.Properties["name"][0].ToString());
            //}
        }
        private DirectorySearcher BuildUserSearcher(DirectoryEntry de)
        {
            DirectorySearcher ds = null;

            ds = new DirectorySearcher(de);

            // Full Name
            ds.PropertiesToLoad.Add("name");

            // Email Address
            ds.PropertiesToLoad.Add("mail");

            // First Name
            ds.PropertiesToLoad.Add("givenname");

            // Last Name (Surname)
            ds.PropertiesToLoad.Add("sn");

            // Login Name
            ds.PropertiesToLoad.Add("userPrincipalName");

            // Distinguished Name
            ds.PropertiesToLoad.Add("distinguishedName");

            ds.PropertiesToLoad.Add("userAccountControl");

            return ds;
        }


        public bool AuthenticateUser(string domainName, string userName, string password)
        {
            bool ret = false;

            try
            {
                DirectoryEntry de = new DirectoryEntry("LDAP://" + domainName, userName, password);
                DirectorySearcher dsearch = new DirectorySearcher(de);
                SearchResult results = null;

                results = dsearch.FindOne();

                ret = true;
            }
            catch
            {
                ret = false;
            }

            return ret;
        }

    }
}
