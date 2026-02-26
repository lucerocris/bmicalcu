namespace bmi;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(WeightEntry.Text, out double weight) &&
            double.TryParse(HeightEntry.Text, out double height) &&
            height > 0)
        {
            double heightInMeters = height / 100;
            double bmi = weight / (heightInMeters * heightInMeters);

            ResultLabel.Text = $"Your BMI: {bmi:F1}";

            CategoryLabel.Text = bmi switch
            {
                < 18.5 => "Underweight",
                < 25.0 => "Normal weight",
                < 30.0 => "Overweight",
                _ => "Obese"
            };
        }
        else
        {
            ResultLabel.Text = "Please enter valid numbers.";
            CategoryLabel.Text = "";
        }
    }
}
