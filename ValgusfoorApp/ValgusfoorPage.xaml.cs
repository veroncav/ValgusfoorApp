using System;
using Microsoft.Maui.Controls;

namespace ValgusfoorApp
{
    public partial class ValgusfoorPage : ContentPage
    {
        bool isOn = false;

        public ValgusfoorPage()
        {
            InitializeComponent();
        }

        private void OnTurnOnClicked(object sender, EventArgs e)
        {
            isOn = true;
            statusLabel.Text = "Vali valgus";
            redLight.BackgroundColor = Colors.Red;
            yellowLight.BackgroundColor = Colors.Yellow;
            greenLight.BackgroundColor = Colors.Green;
        }

        private void OnTurnOffClicked(object sender, EventArgs e)
        {
            isOn = false;
            statusLabel.Text = "Lülita esmalt foor sisse";
            redLight.BackgroundColor = Colors.Gray;
            yellowLight.BackgroundColor = Colors.Gray;
            greenLight.BackgroundColor = Colors.Gray;
        }

        private async void OnRedTapped(object sender, EventArgs e)
        {
            if (!isOn) return;

            await redLight.ScaleTo(1.2, 150);
            await redLight.FadeTo(0.5, 150);
            await redLight.ScaleTo(1.0, 150);
            await redLight.FadeTo(1.0, 150);

            statusLabel.Text = "Seisa!";
        }

        private async void OnYellowTapped(object sender, EventArgs e)
        {
            if (!isOn) return;

            await yellowLight.ScaleTo(1.2, 150);
            await yellowLight.FadeTo(0.5, 150);
            await yellowLight.ScaleTo(1.0, 150);
            await yellowLight.FadeTo(1.0, 150);

            statusLabel.Text = "Valmista!";
        }

        private async void OnGreenTapped(object sender, EventArgs e)
        {
            if (!isOn) return;

            await greenLight.ScaleTo(1.2, 150);
            await greenLight.FadeTo(0.5, 150);
            await greenLight.ScaleTo(1.0, 150);
            await greenLight.FadeTo(1.0, 150);

            statusLabel.Text = "Sõida!";
        }
    }
}
