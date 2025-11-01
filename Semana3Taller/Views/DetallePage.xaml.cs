using Semana3Taller.Models;
using System.Text;

namespace Semana3Taller.Views;

public partial class DetallePage : ContentPage
{
    private readonly Contacto contacto;

    public DetallePage(Contacto contacto)
    {
        InitializeComponent();
        this.contacto = contacto;
        Render();
    }

    void Render()
    {
        lblTipo.Text = $"Tipo Identificación: {contacto.TipoIdentificacion}";
        lblId.Text = $"Identificación: {contacto.Identificacion}";
        lblNombres.Text = $"Nombres: {contacto.Nombres}";
        lblApellidos.Text = $"Apellidos: {contacto.Apellidos}";
        lblFecha.Text = $"Fecha: {contacto.Fecha:yyyy-MM-dd}";
        lblCorreo.Text = $"Correo: {contacto.Correo}";
        lblSalario.Text = $"Salario: {contacto.Salario:C}";
        lblIESS.Text = $"Aporte IESS (9.45%): {contacto.AporteIess():C}";
    }

    async void OnExportarClicked(object sender, EventArgs e)
    {
        var sb = new StringBuilder();
        sb.AppendLine("DETALLE DE CONTACTO");
        sb.AppendLine($"Tipo: {contacto.TipoIdentificacion}");
        sb.AppendLine($"Identificación: {contacto.Identificacion}");
        sb.AppendLine($"Nombres: {contacto.Nombres}");
        sb.AppendLine($"Apellidos: {contacto.Apellidos}");
        sb.AppendLine($"Fecha: {contacto.Fecha:yyyy-MM-dd}");
        sb.AppendLine($"Correo: {contacto.Correo}");
        sb.AppendLine($"Salario: {contacto.Salario:0.00}");
        sb.AppendLine($"Aporte IESS: {contacto.AporteIess():0.00}");

        var fileName = $"contacto_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        var path = Path.Combine(FileSystem.AppDataDirectory, fileName);
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);

        await Share.RequestAsync(new ShareFileRequest
        {
            Title = "Exportar contacto",
            File = new ShareFile(path)
        });
    }
    //Daniel Torres
}
