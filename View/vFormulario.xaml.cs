using jmedinaTaller3.Models;
using System.Globalization;
using Microsoft.Maui.Controls;
namespace jmedinaTaller3.View;

public partial class vFormulario : ContentPage
{
    private const decimal PorcentajeIESS = 0.0945m;
    public vFormulario()
	{
		InitializeComponent();
	}

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        string errorMensaje = string.Empty;

        // 1. Validaciones Básicas de Campos
        if (string.IsNullOrWhiteSpace(entryIdentificaion.Text) || IdentificacionPK.SelectedIndex == -1)
        {
            errorMensaje += "Debe seleccionar un tipo de identificación e ingresar el número.\n";
        }
        if (string.IsNullOrWhiteSpace(entryNombre.Text))
        {
            errorMensaje += "El campo Nombres es obligatorio.\n";
        }

        // 2. Validación de Longitud de Identificación
        string tipoId = IdentificacionPK.SelectedItem?.ToString();
        string numeroId = entryIdentificaion.Text;

        if (tipoId == "Cédula" && numeroId.Length != 10)
        {
            errorMensaje += "La Cédula debe tener exactamente 10 dígitos.\n";
        }
        else if (tipoId == "Ruc" && numeroId.Length != 13)
        {
            errorMensaje += "El RUC debe tener exactamente 13 dígitos.\n";
        }
        

       
        decimal salario = 0.00m;
        string salarioTextoLimpio = entrySalario.Text.Replace("$", "").Trim(); 

        
        bool parseoExitoso = decimal.TryParse(
            salarioTextoLimpio,
            NumberStyles.Currency | NumberStyles.Number, // Permite formato de moneda o número
            new CultureInfo("es-EC"), 
            out salario);

        
        if (!parseoExitoso)
        {
            parseoExitoso = decimal.TryParse(
                salarioTextoLimpio,
                NumberStyles.Currency | NumberStyles.Number,
                CultureInfo.InvariantCulture, 
                out salario);
        }

        if (!parseoExitoso || salario < 0)
        {
            errorMensaje += "El Salario debe ser un valor numérico positivo. Use punto o coma como separador decimal.\n";
        }

        // 4. Mostrar Errores o Continuar
        if (!string.IsNullOrEmpty(errorMensaje))
        {
            await DisplayAlert("Error de Formulario", errorMensaje, "OK");
            return;
        }

        // 5. Cálculo del Aporte IESS 
        decimal aporteCalculado = salario * PorcentajeIESS;

        // 6. Crear el objeto Empleado
        var nuevoEmpleado = new Empleado
        {
            TipoIdentificacion = tipoId,
            NumeroIdentificacion = numeroId,
            Nombres = entryNombre.Text,
            Apellidos = entryApellidos.Text,
            FechaNacimiento = fechaPK.Date,
            Correo = entryCorreo.Text,
            Salario = salario,
            AporteIESS = aporteCalculado
        };

        // 7. Navegar a la nueva página
        await this.Navigation.PushAsync(new vDatos(nuevoEmpleado));
    }

    private void BtnLimpiar_Clicked(object sender, EventArgs e)
    {
        entryIdentificaion.Text = string.Empty;
        entryNombre.Text = string.Empty;
        entryApellidos.Text = string.Empty;
        entryCorreo.Text = string.Empty; 
        fechaPK.Date = DateTime.Now;
        entrySalario.Text = string.Empty;
		IdentificacionPK.SelectedIndex = -1;
    }
}