namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class HorizontalInfo
    {
        public HorizontalInfo()
        {
        }

        public HorizontalInfo(string pId
                            , string pNumOS
                            , string pDtaCriacao
                            , string pAno
                            , string pPeriodo
                            , string pCodLog1
                            , string pNomLog1
                            , string pCodLog2
                            , string pNomLog2
                            , string pNumLogInicio
                            , string pNumLogFim
                            , string pCodBairro
                            , string pCodSetor
                            , string pLatitude
                            , string pLongitude
                            , string pResponsavelOS
                            , string pResponsavelGER
                            , string pTpoServico
                            , string pIndProcedencia
                            , string pDscProcedencia
                            , string pTpoExecServico
                            , string pIndMOPCTDA
                            , string pNumMedicaoMOP
                            , string pReferenciaOSCTDA
                            , string pNumMedicaoCTDA
                            , string pDtaInicioServ
                            , string pDtaTerminoServ
                            , string pDscHrInicioServ
                            , string pDtaHrTerminoServ
                            , string pTpoGeometria
                            , string pEndereco
                            , string pNomLogComp
                            , string pCodLogComp
                            , string pNomBairroComp
                            , string pCodBairroComp
                            , string pDscDocumento
                            , string pNumOsComp
                            , string pEdicaoDisponivel
                            , string pEmailUsuarioEdicao)
        {
            Id = pId;
            NumOS = pNumOS;
            DtaCriacao = pDtaCriacao;
            Ano = pAno;
            Periodo = pPeriodo;
            CodLog1 = pCodLog1;
            NomLog1 = pNomLog1;
            CodLog2 = pCodLog2;
            NomLog2 = pNomLog2;
            NumLogInicio = pNumLogInicio;
            NumLogFim = pNumLogFim;
            CodBairro = pCodBairro;
            CodSetor = pCodSetor;
            Latitude = pLatitude;
            Longitude = pLongitude;
            ResponsavelOS = pResponsavelOS;
            ResponsavelGER = pResponsavelGER;
            TpoServico = pTpoServico;
            IndProcedencia = pIndProcedencia;
            DscProcedencia = pDscProcedencia;
            TpoExecServico = pTpoExecServico;
            IndMOPCTDA = pIndMOPCTDA;
            NumMedicaoMOP = pNumMedicaoMOP;
            ReferenciaOSCTDA = pReferenciaOSCTDA;
            NumMedicaoCTDA = pNumMedicaoCTDA;
            DtaInicioServ = pDtaInicioServ;
            DtaTerminoServ = pDtaTerminoServ;
            DscHrInicioServ = pDscHrInicioServ;
            DtaHrTerminoServ = pDtaHrTerminoServ;
            TpoGeometria = pTpoGeometria;
            Endereco = pEndereco;
            NomLogComp = pNomLogComp;
            CodLogComp = pCodLogComp;
            NomBairroComp = pNomBairroComp;
            CodBairroComp = pCodBairroComp;
            DscDocumento = pDscDocumento;
            NumOsComp = pNumOsComp;
            EdicaoDisponivel = pEdicaoDisponivel;
            EmailUsuarioEdicao = pEmailUsuarioEdicao;
        }
        public string Id { get; set; }
        public string NumOS { get; set; }
        public string DtaCriacao { get; set; }
        public string Ano { get; set; }
        public string Periodo { get; set; }
        public string CodLog1 { get; set; }
        public string NomLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string NomLog2 { get; set; }
        public string NumLogInicio { get; set; }
        public string NumLogFim { get; set; }
        public string CodBairro { get; set; }
        public string NomBairro { get; set; }
        public string CodSetor { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string ResponsavelOS { get; set; }
        public string ResponsavelGER { get; set; }
        public string TpoServico { get; set; }
        public string DscServicoOS { get; set; }
        public string IndProcedencia { get; set; }
        public string DscProcedencia { get; set; }
        public string TpoExecServico { get; set; }
        public string IndMOPCTDA { get; set; }
        public string NumMedicaoMOP { get; set; }
        public string ReferenciaOSCTDA { get; set; }
        public string NumMedicaoCTDA { get; set; }
        public string DscServicoCTDA { get; set; }
        public string DtaInicioServ { get; set; }
        public string DtaTerminoServ { get; set; }
        public string DscHrInicioServ { get; set; }
        public string DtaHrTerminoServ { get; set; }
        public string TpoGeometria { get; set; }
        public string Endereco { get; set; }
        public string NomLogComp { get; set; }
        public string CodLogComp { get; set; }
        public string NomBairroComp { get; set; }
        public string CodBairroComp { get; set; }
        public string DscDocumento { get; set; }
        public string NumOsComp { get; set; }
        public string EdicaoDisponivel { get; set; }
        public string EmailUsuarioEdicao { get; set; }
        public int TpoConteudo { get; set; }
    }
}