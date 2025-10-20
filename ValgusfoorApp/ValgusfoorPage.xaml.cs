using Microsoft.Maui.Controls;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ValgusfoorApp
{
    public partial class ValgusfoorPage : ContentPage
    {
        bool isOn = false;
        bool isDayMode = false;
        bool isNightMode = false;
        CancellationTokenSource? cts;

        public ValgusfoorPage()
        {
            InitializeComponent();
        }

        private void ResetLights()
        {
            redLight.BackgroundColor = Colors.Gray;
            yellowLight.BackgroundColor = Colors.Gray;
            greenLight.BackgroundColor = Colors.Gray;
            timerLabel.Text = "";
        }

        private void OnTurnOnClicked(object sender, EventArgs e)
        {
            isOn = true;
            isDayMode = false;
            isNightMode = false;
            cts?.Cancel();
            statusLabel.Text = "Foor on sisse lülitatud";
            ResetLights();
        }

        private void OnTurnOffClicked(object sender, EventArgs e)
        {
            isOn = false;
            isDayMode = false;
            isNightMode = false;
            cts?.Cancel();
            statusLabel.Text = "Foor on välja lülitatud";
            ResetLights();
        }

        private async void OnDayModeClicked(object sender, EventArgs e)
        {
            if (!isOn)
            {
                await DisplayAlert("Hoiatus", "Lülita esmalt foor sisse!", "OK");
                return;
            }

            isDayMode = true;
            isNightMode = false;
            cts?.Cancel();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            statusLabel.Text = "Päevarežiim aktiivne";
            ResetLights();

            _ = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    // Punane – 3s
                    await ShowLight("red", 3, token);
                    // Punane + Kollane – 1s
                    await ShowLight("red_yellow", 1, token);
                    // Roheline – 3s
                    await ShowLight("green", 3, token);
                    // Kollane – 1s
                    await ShowLight("yellow", 1, token);
                }
            });
        }

        private async void OnNightModeClicked(object sender, EventArgs e)
        {
            if (!isOn)
            {
                await DisplayAlert("Hoiatus", "Lülita esmalt foor sisse!", "OK");
                return;
            }

            isNightMode = true;
            isDayMode = false;
            cts?.Cancel();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            statusLabel.Text = "Öörežiim aktiivne";
            ResetLights();

            _ = Task.Run(async () =>
            {
                bool on = false;
                while (!token.IsCancellationRequested)
                {
                    on = !on;
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        yellowLight.BackgroundColor = on ? Colors.Yellow : Colors.Gray;
                        redLight.BackgroundColor = Colors.Gray;
                        greenLight.BackgroundColor = Colors.Gray;
                        timerLabel.Text = on ? "Öörežiim – Kollane vilgub" : "";
                    });
                    await Task.Delay(500, token);
                }
            });
        }

        private async Task ShowLight(string mode, int seconds, CancellationToken token)
        {
            for (int i = seconds; i >= 0; i--)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    switch (mode)
                    {
                        case "red":
                            redLight.BackgroundColor = Colors.Red;
                            yellowLight.BackgroundColor = Colors.Gray;
                            greenLight.BackgroundColor = Colors.Gray;
                            timerLabel.Text = $"Punane – {i}s";
                            break;
                        case "red_yellow":
                            redLight.BackgroundColor = Colors.Red;
                            yellowLight.BackgroundColor = Colors.Yellow;
                            greenLight.BackgroundColor = Colors.Gray;
                            timerLabel.Text = $"Punane + Kollane – {i}s";
                            break;
                        case "yellow":
                            redLight.BackgroundColor = Colors.Gray;
                            yellowLight.BackgroundColor = Colors.Yellow;
                            greenLight.BackgroundColor = Colors.Gray;
                            timerLabel.Text = $"Kollane – {i}s";
                            break;
                        case "green":
                            redLight.BackgroundColor = Colors.Gray;
                            yellowLight.BackgroundColor = Colors.Gray;
                            greenLight.BackgroundColor = Colors.Green;
                            timerLabel.Text = $"Roheline – {i}s";
                            break;
                    }
                });

                await Task.Delay(1000, token);
            }
        }
    }
}
