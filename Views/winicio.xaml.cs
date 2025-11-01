

namespace lgavidiaS2.Views;

public partial class winicio : ContentPage
{
	public winicio()
	{
		InitializeComponent();
	}
    private void btnMostrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            //variables
            string Nombre = txtNombre.Text;
            string Pais = pkPaises.Items[pkPaises.SelectedIndex].ToString();
            string Fecha = dpfecha.Date.ToString();

            //impresion labels

            lblNombre.Text = "NOMBRE =  " + Nombre;
            lblPaís.Text = "PAÍS =  " + Pais;
            lblfecha.Text = "FECHA =   " + Fecha;

        }
        catch (Exception ex)
        {

            lblerror.Text = " ERROR " + ex.Message;
            DisplayAlert("ALERTA DE ERROR", ex.Message, "CERRAR");
        }


    }

}