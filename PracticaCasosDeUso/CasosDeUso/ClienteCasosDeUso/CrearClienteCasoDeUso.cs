using Practica.Entidades.Entidades;
using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    public class CrearClienteCasoDeUso : ICrearClientePuertoDeEntrada
    {

        readonly IClienteRepositorio _crearclienterepositorio;
        readonly ICrearClientePuertoDeSalida _presentador;

        public CrearClienteCasoDeUso(IClienteRepositorio crearclienterepositorio, ICrearClientePuertoDeSalida presentador)
        {
            //guardo el parámetro en _crearclienterepositorio
            _crearclienterepositorio = crearclienterepositorio;
            _presentador = presentador;
        }
        public async Task Manejar(CrearClienteSolicitudDTO clienteDTO)// recibe el dto 
        {
            var errores = new List<ValidacionErrorDTO>();// crea lista de errores


            var clienteRespuesta = new CrearClienteEnvoltorio();// contiene la respuesta 

            //var listaClientes = await _crearclienterepositorio.ObtenerTodosClientes();
            //bool dniExiste = listaClientes.Any(c => c.Dni == clienteDTO.Dni);

            //if (dniExiste)
            //{
            //    errores.Add(new ValidacionErrorDTO
            //    {
            //        PropertyName = "Dni",
            //        ErrorMessage = "El DNI ya existe en el sistema."
            //    });

            //    clienteRespuesta.ErroresValidacion = errores;

            //    await _presentador.Manejar(clienteRespuesta);
            //    return;
            //}
            // 1. Primero chequeás si el DNI existe pero está borrado
            var clienteBorrado = await _crearclienterepositorio.ObtenerClienteBorradoPorDni(clienteDTO.Dni);

            if (clienteBorrado != null)
            {
                clienteRespuesta.PuedeRestaurar = true;
                clienteRespuesta.ClienteEliminadoId = clienteBorrado.Id;
                clienteRespuesta.Mensaje = "El cliente con ese DNI fue eliminado anteriormente. ¿Desea restaurarlo?";
                await _presentador.Manejar(clienteRespuesta);
                return;
            }

            // 2. Luego chequeás si el DNI existe y está activo (igual que antes)
            var listaClientes = await _crearclienterepositorio.ObtenerTodosClientes();
            bool dniExiste = listaClientes.Any(c => c.Dni == clienteDTO.Dni);

            if (dniExiste)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Dni",
                    ErrorMessage = "El DNI ya existe en el sistema."
                });

                clienteRespuesta.ErroresValidacion = errores;
                await _presentador.Manejar(clienteRespuesta);
                return;
            }
            try
            {
                Validador.Contra(clienteDTO.Dni, "DNI")
                   .NotNullOrEmpty()
                   .MinLength(6)
                   .MaxLength(8)
                   .SoloNumeros();

                Validador.Contra(clienteDTO.NombreCliente, "Nombre Cliente")
                   .NotNullOrEmpty()
                   .MinLength(3)
                   .MaxLength(30);
                Validador.Contra(clienteDTO.ApellidoCliente, "Apellido Cliente")
                   .NotNullOrEmpty()
                   .MinLength(3)
                   .MaxLength(30);

                Validador.Contra(clienteDTO.Direccion, "Direccion")
                   .NotNullOrEmpty()
                   .MinLength(5)
                   .MaxLength(80);

                Validador.Contra(clienteDTO.Telefono, "Teléfono")
                   .NotNullOrEmpty()
                   .MinLength(6)
                   .MaxLength(15)
                   .SoloNumeros();

                if (!string.IsNullOrWhiteSpace(clienteDTO.Correo))
                {
                    Validador.Contra(clienteDTO.Correo, "Correo")
                        .InvalidEmail()
                        .MaxLength(100);
                }



            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Cliente",
                    ErrorMessage = ex.Message
                });

                clienteRespuesta.ErroresValidacion = errores;//guarda errores en clienteRespuesta 
                await _presentador.Manejar(clienteRespuesta);
                return;
            }





            //si no hay errores

            var cliente = new Cliente // crea nueva entidad cliente
            {

                NombreCliente = clienteDTO.NombreCliente,
                ApellidoCliente = clienteDTO.ApellidoCliente,
                Dni = clienteDTO.Dni,
                Direccion = clienteDTO.Direccion,
                Telefono = clienteDTO.Telefono,
                Correo = clienteDTO.Correo,
                FechaCreado = DateTime.Now,
                FechaActualizado = DateTime.Now
            };


            await _crearclienterepositorio.CrearCliente(cliente);
            await _crearclienterepositorio.GuardarCambios();


            clienteRespuesta.IdCliente = cliente.Id; //id del cliente a IdCliente del envoltorio

            await _presentador.Manejar(clienteRespuesta);



        }
    }
}
