using System;
using System.Windows.Forms;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Presentadores;

namespace PracticaPresentacion.Formularios
{
    public partial class FormCliente : Form
    {
        private readonly ICrearClientePuertoDeEntrada _casoDeUso;
        private readonly ICrearClientePresentador _presentador;

        public FormCliente(
            ICrearClientePuertoDeEntrada casoDeUso,
            ICrearClientePresentador presentador)
        {
            _casoDeUso = casoDeUso;
            _presentador = presentador;
            InitializeComponent();
        }

        private void FormCliente_Load(object sender, EventArgs e)
        {
            // Acá podrías usar _casoDeUso o _presentador si querés cargar datos
        }
    }
}

