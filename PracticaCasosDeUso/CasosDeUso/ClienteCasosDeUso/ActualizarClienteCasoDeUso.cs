using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    public class ActualizarClienteCasoDeUso : IActualizarClientePuertoDeEntrada
    {
        private readonly IActualizarClientePuertoDeSalida _presentador; //declaro un campo privado donde se va a guardar lo que me llegue por el constructor
        private readonly IClienteRepositorio _actualizarclienterepositorio;


        public ActualizarClienteCasoDeUso(IClienteRepositorio actualizarclienterepositorio, IActualizarClientePuertoDeSalida presentador)
        //recibo un objeto actualizarclienterepositorio por inyección de dependencias que implementa la interfaz
        {
            _presentador = presentador; //guardo el objeto en el campo privado
            _actualizarclienterepositorio = actualizarclienterepositorio;
        }
        public async Task Manejar(ActualizarClienteSolicitud clienteDTO) //método que recibe un objeto clienteDTO de tipo ActualizarClienteSolicitud que contiene los datos del cliente a actualizar
        {
            var errores = new List<ValidacionErrorDTO>();  //lista para almacenar los errores

            var clienteRespuesta = new ActualizarClienteEnvoltorio(); //instancio un objeto de tipo ActualizarClienteEnvoltorio para la respuesta
            if (clienteDTO.IdCliente <= 0) //valido que el id del cliente sea mayor que cero
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdCliente",
                    ErrorMessage = "El ID del cliente es obligatorio y debe ser mayor que cero."
                });
                clienteRespuesta.Errores = errores; //agrego los errores a la lista de errores que declaré arriba
                await _presentador.Manejar(clienteRespuesta);//envío la respuesta al presentador
                return;
            }

            //buscar el cliente existente por su id en la base de datos
            var clienteExistente = await _actualizarclienterepositorio.ObtenerClientePorId(clienteDTO.IdCliente);

            if (clienteExistente == null)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdCliente",
                    ErrorMessage = "El cliente ingresado no existe"
                });
                clienteRespuesta.Errores = errores;
                await _presentador.Manejar(clienteRespuesta);
                return;
            }
            try
            {

                if (!string.IsNullOrWhiteSpace(clienteDTO.NombreCliente) && clienteDTO.NombreCliente != "string")
                {
                    Validador.Contra(clienteDTO.NombreCliente, "Nombre Cliente")
                        .MinLength(3)
                        .MaxLength(30);

                    clienteExistente.NombreCliente = clienteDTO.NombreCliente;
                }
                if (!string.IsNullOrWhiteSpace(clienteDTO.ApellidoCliente) && clienteDTO.ApellidoCliente != "string")
                {
                    Validador.Contra(clienteDTO.ApellidoCliente, "Apellido Cliente")
                        .MinLength(3)
                        .MaxLength(30);

                    clienteExistente.ApellidoCliente = clienteDTO.ApellidoCliente;
                }
                if (!string.IsNullOrWhiteSpace(clienteDTO.Dni) && clienteDTO.Dni != "string")
                {
                    Validador.Contra(clienteDTO.Dni, "Dni")
                        .MinLength(7)
                        .MaxLength(8);
                }

                if (!string.IsNullOrWhiteSpace(clienteDTO.Direccion) && clienteDTO.Direccion != "string")
                {
                    Validador.Contra(clienteDTO.Direccion, "Dirección")
                        .MinLength(5)
                        .MaxLength(80);

                    clienteExistente.Direccion = clienteDTO.Direccion;
                }
                if (!string.IsNullOrWhiteSpace(clienteDTO.Telefono) && clienteDTO.Telefono != "string")
                {
                    Validador.Contra(clienteDTO.Telefono, "Teléfono")
                        .MinLength(6)
                        .MaxLength(15)
                        .SoloNumeros();
                    clienteExistente.Telefono = clienteDTO.Telefono;
                }

                if (!string.IsNullOrWhiteSpace(clienteDTO.Correo) && clienteDTO.Correo != "string")
                {
                    Validador.Contra(clienteDTO.Correo, "Correo")
                        .InvalidEmail()
                        .MaxLength(100);
                    clienteExistente.Correo = clienteDTO.Correo;
                }
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Cliente",
                    ErrorMessage = ex.Message
                });

                clienteRespuesta.Errores = errores;
                await _presentador.Manejar(clienteRespuesta);
                return;
            }

            clienteExistente.FechaActualizado = DateTime.Now; //actualizo la fecha de actualización


            await _actualizarclienterepositorio.GuardarCambios(); //llamo al método guardar cambios del repositorio para persistir los cambios en la base de datos 

            clienteRespuesta.IdCliente = clienteExistente.Id; //asigno el id del cliente actualizado a la respuesta
            clienteRespuesta.Mensaje = "Cliente actualizado correctamente";//asigno un mensaje de éxito a la respuesta

            await _presentador.Manejar(clienteRespuesta); //envío la respuesta al presentador
        }
    }
}
