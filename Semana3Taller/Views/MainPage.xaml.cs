using Semana3Taller.Models;

namespace Semana3Taller.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    async void OnGuardarClicked(object sender, EventArgs e)
    {
        var errores = new List<string>();
        var tipo = pkTipoId.SelectedItem?.ToString() ?? "";
        if (string.IsNullOrEmpty(tipo)) errores.Add("Seleccione el tipo de identificación.");

        var id = txtIdentificacion.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(id)) errores.Add("Ingrese la identificación.");
        if (tipo == "CI" && id.Length != 10) errores.Add("La CI debe tener 10 dígitos.");
        if (tipo == "RUC" && id.Length != 13) errores.Add("El RUC debe tener 13 dígitos.");

        var nombres = txtNombres.Text?.Trim() ?? "";
        var apellidos = txtApellidos.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(nombres)) errores.Add("Ingrese nombres.");
        if (string.IsNullOrEmpty(apellidos)) errores.Add("Ingrese apellidos.");

        var correo = txtCorreo.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(correo) || !correo.Contains("@"))
            errores.Add("Ingrese un correo válido.");

        if (!decimal.TryParse(txtSalario.Text?.Replace(",", "."), out var salario) || salario <= 0)
            errores.Add("Ingrese un salario válido.");

        if (errores.Count > 0)
        {
            await DisplayAlert("Errores", string.Join("\n• ", errores), "OK");
            return;
        }

        var contacto = new Contacto
        {
            TipoIdentificacion = tipo,
            Identificacion = id,
            Nombres = nombres,
            Apellidos = apellidos,
            Fecha = dpFecha.Date,
            Correo = correo,
            Salario = salario
        };

        await Navigation.PushAsync(new DetallePage(contacto));
    }
}
