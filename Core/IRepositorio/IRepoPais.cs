using System;
using Core.Dto;
using Core.Entidades;
namespace Core.IRepositorio
{
    public interface IRepoPais
    {
        IEnumerable<Pais> GetPaises();
        Pais? DetallePais(int idPais);
        Pais? AltaPais(Pais pais);
    }
}