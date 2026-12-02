using Core.Dto;
using Core.Entidades;

namespace Core.IService;
public interface IPais
{
    Result<IEnumerable<Pais>> GetPais();
    Result<Pais> DetallePais(int idPais);
    Result<Pais> AltaPais(Pais pais);    
}
