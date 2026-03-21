using Practica.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface ITipoProductoRepositorio : IUnidadDeTrabajo
    {
        Task<Producto> ObtenerTipoProductoPorId(int idTipoProducto);
        Task CrearTipoProducto(Producto tipoProducto);
        Task ActualizarTipoProducto(Producto tipoProducto);
        Task BorrarTipoProducto(int idTipoProducto);
        Task<List<Producto>> ObtenerTodosTipoProducto();
    }
}
