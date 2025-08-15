using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;

/// <summary>
/// Descripción breve de ServicePLD
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class ServicePLD : System.Web.Services.WebService {

    ParametersPLD oP = new ParametersPLD();
    Engine oE = new Engine();
    public string cdgEmpresa;

    public ServicePLD() {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    //SERVICIO ENCARGADO DE LA ACCION DE CRITERIO DE RIESGO (PLD)
    [WebMethod]
    public string setAccionCriterioRiesgo(string tipoCrit, string codigo, string nivel)
    {
        string sql = string.Empty;
        string empresa = cdgEmpresa;
        string status = string.Empty;
        int iRes = 0;

        try
        {
            iRes = oE.myExecuteNonQuery(ref status, "SPACCIONCRITERIORIESGO", CommandType.StoredProcedure,
              oP.ParamsAccionCriterioRiesgo(tipoCrit, codigo, nivel));

            return status;
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            return "0 " + mensaje;
        }
    }

    //METODO QUE PERMITE REGISTRAR PARAMETROS DE PLD
    [WebMethod]
    public string setAccionParametrosPLD(string usuario, int tipo, string numParcial, decimal montoRef, string numTrans, string moneda, string correo_of, string moneda_ext)
    {
        string sql = string.Empty;
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        int iRes = 0;
        string status = string.Empty;
        try
        {
            iRes = oE.myExecuteNonQuery(ref status, "SPALTAPARAMSPLD", CommandType.StoredProcedure,
                                        oP.ParamsAccionParamsPLD(empresa, usuario, tipo, numParcial, montoRef,
                                                                 numTrans, moneda, correo_of, moneda_ext));
            return status;
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            return mensaje;
        }
    }

    //SERVICIO ENCARGADO DE PROCESAR EL DICTAMEN DE LAS ALERTAS DE LAVADO
    [WebMethod]
    public string setProcesaAlerta(string alta, string sec, string tipo, string cdgFunc, string dictamen, string justifica, string usuario)
    {
        string sql = string.Empty;
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        int iRes = 0;
        string status = string.Empty;
        try
        {
            iRes = oE.myExecuteNonQuery(ref status, "SPPROCESAALERTA", CommandType.StoredProcedure,
            oP.ParamsProcesaAlerta(empresa, alta, sec, tipo, cdgFunc, dictamen, justifica, usuario));

            return status;
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            return mensaje;
        }
    }
}

