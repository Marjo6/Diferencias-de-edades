namespace Diferencias_de_edades
{
    public partial class MainPage : ContentPage
    {
      

        public MainPage()
        {
            InitializeComponent();
        }
        private async void Button_Clicked(object sender, EventArgs e)
        {
            // 1. Validar que ninguna de las entradas esté vacía
            if (string.IsNullOrWhiteSpace(entryEdad1.Text) || string.IsNullOrWhiteSpace(entryEdad2.Text))
            {
                await DisplayAlert("Error", "Introduce ambas edades", "ok");
                return;
            }

            // 2. Convertir los valores a int y calcular la diferencia
            if (int.TryParse(entryEdad1.Text, out int edad1) &&
                int.TryParse(entryEdad2.Text, out int edad2))
            {
                // Usamos Math.Abs para garantizar que la diferencia sea un número positivo
                int diferencia = Math.Abs(edad1 - edad2);

                // 3. Asignar el resultado al Entry
                entryResultado.Text = diferencia.ToString();
            }
            else
            {
                // En caso de que se ingrese un dato no numérico
                await DisplayAlert("Error", "Ingresa números válidos para las edades", "ok");
            }
        }

    }
}
