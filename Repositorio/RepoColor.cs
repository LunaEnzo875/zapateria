using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;

namespace ZapatosRepo;

public class RepoColor : Repo, IRepoColor
{
    private readonly IAdo _ado;

    public RepoColor(IAdo _ado) : base(_ado)
    {
        this._ado = _ado;
    }
    private static readonly string _Color = "SELECT * FROM Color";
    public IEnumerable<Color> GetColor() => _conexion.Query<Color>(_Color);

    private static readonly string _detalleColor = "SELECT * FROM Color WHERE idColor = @idColor";
    public Color? DetalleColor(int idColor)
    {
        return _conexion.QueryFirstOrDefault<Color>(_detalleColor, new { idColor });
    }

    private static readonly string _altaColor 
    = @"INSERT INTO Color (nombre)
        VALUES (@Nombre);
        SELECT LAST_INSERT_ID();";

    public void AltaColor(Color color)
    {
        color.idColor = _conexion.ExecuteScalar<int>(_altaColor, new { 
            Nombre = color.nombre
         });
    }

}