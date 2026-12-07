
using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;
using ZapatosRepo;

namespace Repositorio
{
public class RepoPais :Repo, IRepoPais
    {
        private readonly IAdo _ado;

        public RepoPais(IAdo _ado) : base(_ado)
        {
            this._ado = _ado;
        }

        private static readonly string _Pais
        = "SELECT * FROM Pais";
        IEnumerable<Pais> IRepoPais.GetPaises() => _conexion.Query<Pais>(_Pais);


        private static readonly string _queryDetallePais
            = @"SELECT * FROM Pais WHERE idPais = @idPais";
        public Pais? DetallePais(int idPais)
        {
            return _conexion.QueryFirstOrDefault<Pais>(_queryDetallePais, new { idPais });
        }

        private static readonly string _queryAltaPais
            = @"INSERT INTO Pais (nombre) VALUES (@Nombre);
                SELECT LAST_INSERT_ID();";
        public Pais? AltaPais(Pais pais)
        {
            pais.idPais = _conexion.ExecuteScalar<int>(_queryAltaPais, new
            {
                pais.Nombre
            });
            return DetallePais(pais.idPais);
        }
    }
}
