using MySql.Data.MySqlClient;
using Core.IService;
using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Dapper;
namespace ZapatosRepo;

public class Repocliente : Repo, IRepoCliente
{
    private readonly IAdo _ado;

    public Repocliente(IAdo _ado) : base(_ado)
    {
        this._ado = _ado;
    }

    private static readonly string _Clientes
        = "SELECT * FROM Cliente";
    public IEnumerable<Cliente> GetClientes() => _conexion.Query<Cliente>(_Clientes);

    private static readonly string _queryDetalleCliente 
        = @"SELECT * FROM Cliente WHERE idCliente = @idCliente";
    
    public Cliente? DetalleCliente(int idCliente) 
    {
        return _conexion.QueryFirstOrDefault<Cliente>(_queryDetalleCliente, new { idCliente });
    }

    private static readonly string _altaCliente = @"
    INSERT INTO Cliente (dni, nombre, apellido, nacimiento, correo)
    VALUES (@dni, @nombre, @apellido, @nacimiento, @correo);
    SELECT LAST_INSERT_ID();";

    public int AltaCliente(Cliente cliente)
    => _conexion.ExecuteScalar<int>(_altaCliente, new
    {
        cliente.dni,
        cliente.nombre,
        cliente.apellido,
        cliente.nacimiento,
        cliente.correo
    });

    private static readonly string _updateCliente = 
        @"UPDATE Cliente SET dni = @dni, nombre = @nombre, apellido = @apellido, nacimiento = @nacimiento, correo = @correo
        WHERE idCliente = @idCliente";
    public void UpdateCliente(Cliente cliente, int id)
    {
        _conexion.Execute(_updateCliente, new { cliente.dni, cliente.nombre, cliente.apellido, cliente.nacimiento, cliente.correo, idCliente = id });
    }

    private static readonly string _existeDni =
    "SELECT EXISTS(SELECT 1 FROM Cliente WHERE dni = @dni);";

    public bool ExisteDni(int dni)
    => _conexion.ExecuteScalar<bool>(_existeDni, new { dni });
}