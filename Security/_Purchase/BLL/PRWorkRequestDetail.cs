using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class PRWorkRequestDetail
    {
        #region  Attributes 


        private Int32 m_nId = 0;

        private Int32 m_nPRWOR_ID = 0;

        private Int32 m_nJobID = 0;

        private String m_strDescription = String.Empty;

        private String m_strUnit = String.Empty;

        private Int32 m_nQuantity = 0;

        private Decimal m_dRate = 0;

        private Decimal m_dAmount = 0;

#endregion

#region  Constructors 

#endregion

#region  Properties 

public Int32 Id
{
    get
    {
        return m_nId;

    }
    set
    {
        m_nId = value;

    }
}

public Int32 PRWOR_ID
{
    get
    {
        return m_nPRWOR_ID;

    }
    set
    {
        m_nPRWOR_ID = value;

    }
}

public Int32 JobID
{
    get
    {
        return m_nJobID;

    }
    set
    {
        m_nJobID = value;

    }
}

public String Description
{
    get
    {
        return m_strDescription;

    }
    set
    {
        m_strDescription = value;

    }
}

public String Unit
{
    get
    {
        return m_strUnit;

    }
    set
    {
        m_strUnit = value;

    }
}

public Int32 Quantity
{
    get
    {
        return m_nQuantity;

    }
    set
    {
        m_nQuantity = value;

    }
}

public Decimal Rate
{
    get
    {
        return m_dRate;

    }
    set
    {
        m_dRate = value;

    }
}

public Decimal Amount
{
    get
    {
        return m_dAmount;

    }
    set
    {
        m_dAmount = value;

    }
}

#endregion

#region  Methods 

#endregion


	}
}
