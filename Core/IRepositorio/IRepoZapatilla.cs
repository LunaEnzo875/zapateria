using System;
using Core.Entidades;
using Core.Dto;
namespace Core.IRepositorio;

    public interface IRepoZapatilla
    {
        IEnumerable<Zapatilla> GetZapatillas();
        Zapatilla? DetalleZapatilla(int idZapatilla);
        Zapatilla? AltaZapatilla(Zapatilla zapatilla);
    }
