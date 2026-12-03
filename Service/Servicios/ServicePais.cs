using Core.IRepositorio;
using Core.Dto;
using Core.IService;
using Core.Entidades;
using calzadosIService;
using FluentValidation; 

namespace ServiceZapatos;
public class ServicePais : IPais
{
    private readonly IRepoPais _repositorioPais;

    public ServicePais(IRepoPais repoPais)
    {
        _repositorioPais = repoPais;
    }

    public Result<IEnumerable<Pais>> GetPais() => Result<IEnumerable<Pais>>.Ok(_repositorioPais.GetPaises());

    public Result<Pais> DetallePais(int idPais)
    {
        var pais = _repositorioPais.DetallePais(idPais);
        return pais is null
            ? Result<Pais>.NotFound($"No se encontró el país con id {idPais}")
            : Result<Pais>.Ok(pais);
    }

    public Result<Pais> AltaPais(Pais pais)
    {
        _repositorioPais.AltaPais(pais);
        return Result<Pais>.Created(pais);
    }
}
