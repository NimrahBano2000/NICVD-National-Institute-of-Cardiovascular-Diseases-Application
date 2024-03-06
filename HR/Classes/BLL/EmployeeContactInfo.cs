using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class EmployeeContactInfo
    {
        #region  Attributes 

		private int m_nID = 0;

		private int m_nEmployeeID = 0;

		private String m_strPrimaryContact = String.Empty;

		private String m_strSecondaryContact = String.Empty;

		private String m_strEmergencyContact = String.Empty;

		private String m_strEmergencyContactName = String.Empty;

		private String m_strEmergencyContactRelation = String.Empty;

		private int m_shDomicileCityId = 0;

		private int m_byDomicileProvinceId = 0;

		public byte[] EmployeeImage = null;

		private String m_strEmail = String.Empty;

		private String m_strPresentAddress = String.Empty;

		private int m_byPresentCountryID = 0;

		private int m_shPresentCityID = 0;

		private int m_byPresentProvinceID = 0;

		private String m_strPermanentAddress = String.Empty;

		private int m_byPermanentCountryID = 0;

		private int m_shPermanentCityID = 0;

		private int m_byPermanentProvinceID = 0;

		private Boolean m_bIsActive = true;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public int ID
		{
			get
			{
				return m_nID;

			}
			set
			{
				m_nID = value;

			}
		}

		public int EmployeeID
		{
			get
			{
				return m_nEmployeeID;

			}
			set
			{
				m_nEmployeeID = value;

			}
		}

		public String PrimaryContact
		{
			get
			{
				return m_strPrimaryContact;

			}
			set
			{
				m_strPrimaryContact = value;

			}
		}

		public String SecondaryContact
		{
			get
			{
				return m_strSecondaryContact;

			}
			set
			{
				m_strSecondaryContact = value;

			}
		}

		public String EmergencyContact
		{
			get
			{
				return m_strEmergencyContact;

			}
			set
			{
				m_strEmergencyContact = value;

			}
		}

		public String EmergencyContactName
		{
			get
			{
				return m_strEmergencyContactName;

			}
			set
			{
				m_strEmergencyContactName = value;

			}
		}

		public String EmergencyContactRelation
		{
			get
			{
				return m_strEmergencyContactRelation;

			}
			set
			{
				m_strEmergencyContactRelation = value;

			}
		}

		public int DomicileCityId
		{
			get
			{
				return m_shDomicileCityId;

			}
			set
			{
				m_shDomicileCityId = value;

			}
		}

		public int DomicileProvinceId
		{
			get
			{
				return m_byDomicileProvinceId;

			}
			set
			{
				m_byDomicileProvinceId = value;

			}
		}

	
		public String Email
		{
			get
			{
				return m_strEmail;

			}
			set
			{
				m_strEmail = value;

			}
		}

		public String PresentAddress
		{
			get
			{
				return m_strPresentAddress;

			}
			set
			{
				m_strPresentAddress = value;

			}
		}

		public int PresentCountryID
		{
			get
			{
				return m_byPresentCountryID;

			}
			set
			{
				m_byPresentCountryID = value;

			}
		}

		public int PresentCityID
		{
			get
			{
				return m_shPresentCityID;

			}
			set
			{
				m_shPresentCityID = value;

			}
		}

		public int PresentProvinceID
		{
			get
			{
				return m_byPresentProvinceID;

			}
			set
			{
				m_byPresentProvinceID = value;

			}
		}

		public String PermanentAddress
		{
			get
			{
				return m_strPermanentAddress;

			}
			set
			{
				m_strPermanentAddress = value;

			}
		}

		public int PermanentCountryID
		{
			get
			{
				return m_byPermanentCountryID;

			}
			set
			{
				m_byPermanentCountryID = value;

			}
		}

		public int PermanentCityID
		{
			get
			{
				return m_shPermanentCityID;

			}
			set
			{
				m_shPermanentCityID = value;

			}
		}

		public int PermanentProvinceID
		{
			get
			{
				return m_byPermanentProvinceID;

			}
			set
			{
				m_byPermanentProvinceID = value;

			}
		}

		public Boolean IsActive
		{
			get
			{
				return m_bIsActive;

			}
			set
			{
				m_bIsActive = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

    }
}
