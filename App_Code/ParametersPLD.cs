using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Oracle.DataAccess.Client;

/// <summary>
/// Summary description for Parameters
/// </summary>
public class ParametersPLD
{
    public ParametersPLD()
    {
    }
    
    #region ORACLE_PARAMETERS

    public OracleParameter[] ParamsAccionCriterioRiesgo(string tipoCrit, string codigo, string nivel)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPOCRIT", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNIVEL", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = tipoCrit;
        OracleParameters[1].Value = codigo;
        OracleParameters[2].Value = nivel;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionParamsPLD(string empresa, string usuario, int tipo, string numParcial, decimal montoRef,
                                                   string numTrans, string moneda, string correo_of, string moneda_ext)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
											   new OracleParameter("prmNUM_PARC", OracleDbType.Int32),
											   new OracleParameter("prmMONTO_REF", OracleDbType.Int32), 
											   new OracleParameter("prmNUM_TRANS", OracleDbType.Int32), 
											   new OracleParameter("prmMONEDA", OracleDbType.Varchar2),
                                               new OracleParameter("prmACTUALIZAPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCORREO_OFICIAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmMONEDA_EXT", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
											   new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = numParcial;
        OracleParameters[2].Value = montoRef;
        OracleParameters[3].Value = numTrans;
        OracleParameters[4].Value = moneda;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Value = correo_of;
        OracleParameters[7].Value = moneda_ext;
        OracleParameters[8].Value = tipo;
        OracleParameters[9].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsProcesaAlerta(string empresa, string alta, string sec, string tipo, string cdgFunc, string dictamen, string justifica,
                                                 string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
											   new OracleParameter("prmALTA", OracleDbType.Varchar2),
											   new OracleParameter("prmSEC", OracleDbType.Varchar2),
											   new OracleParameter("prmTIPO", OracleDbType.Varchar2),
											   new OracleParameter("prmCDGFUNC", OracleDbType.Varchar2),
											   new OracleParameter("prmDICTAMEN", OracleDbType.Varchar2),
											   new OracleParameter("prmJUSTIFICA", OracleDbType.Clob),
											   new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
											   new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = alta;
        OracleParameters[2].Value = sec;
        OracleParameters[3].Value = tipo;
        OracleParameters[4].Value = cdgFunc;
        OracleParameters[5].Value = dictamen;
        OracleParameters[6].Value = justifica;
        OracleParameters[7].Value = usuario;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    #endregion

}
