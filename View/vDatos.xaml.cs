using System.Globalization;
using System.Text;
using jmedinaTaller3.Models;

namespace jmedinaTaller3.View;

public partial class vDatos : ContentPage
{
    private readonly Empleado _empleado;
    public vDatos(Empleado empleado)
	{
		InitializeComponent();
        _empleado = empleado;
        MostrarDatos(_empleado);
    }
    private void MostrarDatos(Empleado empleado)
    {
        CultureInfo culturaDolar = new CultureInfo("en-US");
        lblTipoIdentificacion.Text = empleado.TipoIdentificacion;
        lblNumeroIdentificacion.Text = empleado.NumeroIdentificacion;
        lblNombreCompleto.Text = $"{empleado.Nombres} {empleado.Apellidos}"; 
        lblFechaNacimiento.Text = empleado.FechaNacimiento.ToString("dd/MM/yyyy");
        lblCorreo.Text = empleado.Correo;
        lblSalario.Text = empleado.Salario.ToString("C", culturaDolar); 
        lblAporteIESS.Text = empleado.AporteIESS.ToString("C", culturaDolar);
    }
    private async void BtnExportar_Clicked(object sender, EventArgs e)
    {
        if (_empleado == null)
        {
            await DisplayAlert("Error", "No hay datos de empleado para exportar.", "Aceptar");
            return;
        }

        // Generar el contenido del archivo de texto
        string contenidoTxt = GenerarContenidoEmpleado(_empleado);

        // Guardar o Compartir el archivo
        await CompartirArchivoTxt(_empleado.Nombres, contenidoTxt);
    }

    private string GenerarContenidoEmpleado(Empleado empleado)
    {
        CultureInfo culturaDolar = new CultureInfo("en-US");
        string separador = "------------------------------------------";

        // Usamos StringBuilder para construir el archivo eficientemente
        var sb = new StringBuilder();
        sb.AppendLine("         REPORTE DE DATOS DE EMPLEADO");
        sb.AppendLine(separador);
        sb.AppendLine($"Tipo Identificación: {empleado.TipoIdentificacion}");
        sb.AppendLine($"Nº Identificación:   {empleado.NumeroIdentificacion}");
        sb.AppendLine($"Nombre Completo:     {empleado.Nombres} {empleado.Apellidos}");
        sb.AppendLine($"Fecha Nacimiento:    {empleado.FechaNacimiento.ToString("dd/MM/yyyy")}");
        sb.AppendLine($"Correo Electrónico:  {empleado.Correo}");
        sb.AppendLine(separador);
        sb.AppendLine($"Salario Bruto:       {empleado.Salario.ToString("C", culturaDolar)}");
        sb.AppendLine($"APORTE IESS (9.45%): {empleado.AporteIESS.ToString("C", culturaDolar)}");
        sb.AppendLine(separador);
        sb.AppendLine($"Fecha de Exportación: {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}");

        return sb.ToString();
    }

    // 4. Método para guardar/compartir el archivo usando IShare
    private async Task CompartirArchivoTxt(string nombre, string contenido)
    {
        try
        {
            // 1. Escribir el contenido en un archivo temporal en la caché
            string nombreArchivo = $"Reporte_{nombre.Replace(" ", "_")}_{DateTime.Now.ToString("yyyyMMdd")}.txt";
            string rutaArchivo = Path.Combine(FileSystem.CacheDirectory, nombreArchivo);

            await File.WriteAllTextAsync(rutaArchivo, contenido);

            // 2. Usar la funcionalidad de compartir/guardar de MAUI
            await Share.RequestAsync(new ShareFileRequest
            {
                Title = "Exportar Datos de Empleado",
                File = new ShareFile(rutaArchivo)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error de Exportación", $"No se pudo exportar el archivo: {ex.Message}", "Aceptar");
        }
    }

}