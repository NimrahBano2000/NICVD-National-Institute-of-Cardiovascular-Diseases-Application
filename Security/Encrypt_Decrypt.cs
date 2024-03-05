using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XCrypt;

namespace Security
{
    public partial class Encrypt_Decrypt : FormExtention
    {
        
        private string m_Key = "";
        int _MenuID = Utilities.UserMenu.Encrypt_Decrypt;
        private const string m_InternalKey = "1234567891123456";
        public static bool IsLoaded = false;
        XCryptEngine xe = new XCryptEngine();
        public Encrypt_Decrypt()
        {
            InitializeComponent();
        }

        public Encrypt_Decrypt(int MenuID)
        {
            _MenuID = MenuID;
            InitializeComponent();
        }
        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            txtEncrypt.Text = Encrypt(txtOrignalText.Text);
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

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            txtDecrypt.Text = Decrypt(txtEncrypt.Text);
        }

        private void Encrypt_Decrypt_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
        }

        private void Encrypt_Decrypt_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }
}
