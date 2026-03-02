
namespace AppIMC
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void btnCalcular_Clicked(object sender, EventArgs e)
        {
          double Peso = Convert.ToDouble(txtPeso.Text);
            double Altura = Convert.ToDouble(txtAltura.Text);
            double IMC = (Peso / (Altura*Altura))*10000;
            
           
            if (IMC < 18.5)
            {
                DisplayAlert("Resultado", $"Seu IMC é: {IMC:F2}, Baixo Peso", "OK");

            }else if (IMC< 25){
                DisplayAlert("Resultado", $"Seu IMC é: {IMC:F2} , Peso Ideal", "OK");

            }else if (IMC < 29.9)
            {
                DisplayAlert("Resultado", $"Seu IMC é: {IMC:F2}, Excesso de Peso", "OK");

            }else if (IMC < 35)
            {
                DisplayAlert("Resultado", $"Seu IMC é: {IMC:F2}, Obesidade", "OK");
            }
            else
            {
                DisplayAlert("Resultado", $"Seu IMC é: {IMC:F2} , PROCURE UM MÉDICO!!!!!", "OK");

            }



        }

      
    }

}
//Peso dividido pela altura ao quadrado