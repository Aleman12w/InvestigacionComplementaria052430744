namespace InvestigacionComplementaria052430744;

public partial class Ejercicio5 : ContentPage
{
	public Ejercicio5()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (double.TryParse(txtBase.Text, out double baseRectangulo) &&
            double.TryParse(txtAltura.Text, out double altura))
        {
            if (baseRectangulo > 0 && altura > 0)
            {
                double perimetro =
                    2 * (baseRectangulo + altura);

                double superficie =
                    baseRectangulo * altura;

                lblResultado.Text =
                    $"Base: {baseRectangulo}\n" +
                    $"Altura: {altura}\n\n" +
                    $"Perímetro: {perimetro}\n" +
                    $"Superficie: {superficie}";
            }
            else
            {
                DisplayAlert(
                    "Error",
                    "La base y la altura deben ser mayores que cero.",
                    "Cambialos porfa");
            }
        }
        else
        {
            DisplayAlert(
                "Error",
                "Ingrese valores válidos.",
                "Entendidooo");
        }
    }
}