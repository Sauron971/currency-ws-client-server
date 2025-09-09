using Newtonsoft.Json;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WebSocketAverageApp
{
    public partial class GraphForm : Form
    {
        private List<string> currencyNames = new List<string>() { "usdt", "usdtc", "btc", "eth", "sol" };
        private List<WebSocket> serverClients = new List<WebSocket>();
        private ClientWebSocket externalClient;
        public GraphForm()
        {
            InitializeComponent();
            StartServer();
            StartExternalClient();
        }

        private void btnRecconect_Click(object sender, EventArgs e)
        {
            StartExternalClient();
        }

        private List<Currency> generateCurrencyList(int count)
        {
            var list = new List<Currency>();
            Random rand = new Random();
            for (int i = 0; i < count; i++)
            {
                Currency c = new Currency(
                    currencyNames[rand.Next(currencyNames.Count)],
                    rand.Next(0, 1000));
                list.Add(c);
            }
            return list;
        }
        private async void StartServer()
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/ws/");
            listener.Start();

            _ = Task.Run(async () =>
            {
                while (true)
                {
                    string json = JsonConvert.SerializeObject(generateCurrencyList(3));
                    var msg = Encoding.UTF8.GetBytes(json);
                    lock (serverClients)
                    {
                        foreach (var ws in serverClients.ToArray())
                        {
                            if (ws.State == WebSocketState.Open)
                            {
                                ws.SendAsync(new ArraySegment<byte>(msg), WebSocketMessageType.Text, true, CancellationToken.None);
                                Console.WriteLine($"[WSS] - Sending message: {msg}");
                            }
                        }
                    }
                    await Task.Delay(5000);
                }
            });

            _ = Task.Run(async () =>
            {
                while (true)
                {
                    var ctx = await listener.GetContextAsync();
                    if (ctx.Request.IsWebSocketRequest)
                    {
                        var wsCtx = await ctx.AcceptWebSocketAsync(null);
                        var ws = wsCtx.WebSocket;

                        lock (serverClients) serverClients.Add(ws);

                        _ = Task.Run(async () =>
                        {
                            while (ws.State == WebSocketState.Open)
                            {
                                var result = await ws.ReceiveAsync(new ArraySegment<byte>(new byte[1]), CancellationToken.None);
                                if (result.MessageType == WebSocketMessageType.Close)
                                {
                                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                                    lock (serverClients) serverClients.Remove(ws);
                                }
                            }
                        });
                    }
                    else
                    {
                        ctx.Response.StatusCode = 400;
                        ctx.Response.Close();
                    }
                }
            });
        }

        private async void StartExternalClient()
        {
            externalClient = new ClientWebSocket();
            Uri target = new Uri("ws://localhost:8080/ws2/");

            try
            {
                await externalClient.ConnectAsync(target, CancellationToken.None);
                _ = Task.Run(ReceiveLoop);
                UpdateClientStatus();
            }
            catch (Exception ex)
            {
                Invoke(new Action(() => Console.WriteLine("Client error: " + ex.Message)));
            }
        }

        private async Task ReceiveLoop()
        {
            var buffer = new byte[1024];
            while (externalClient.State == WebSocketState.Open)
            {
                var result = await externalClient.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await externalClient.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                    UpdateClientStatus();
                }
                else
                {
                    string msg = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    Console.WriteLine("Client got: " + msg);
                    List<Currency> receivedCurrency = JsonConvert.DeserializeObject<List<Currency>>(msg);
                    Invoke(new Action(() =>
                    {
                        foreach (var currency in receivedCurrency)
                        {
                            UpdateGraph(currency.CurrencyName, currency.CurrencyPrice);
                        }
                    }));
                }
            }
        }

        private void UpdateClientStatus()
        {
            Invoke(new Action(() =>
            {
                this.radioConnection.Checked = externalClient.State.Equals(WebSocketState.Open);
            }));
        }

        private void UpdateGraph(string name, double price)
        {
            if (chartCurrency.Series.IsUniqueName(name))
            {
                Series sires = new Series();
                sires.Name = name;
                sires.ChartType = SeriesChartType.Spline;
                sires.BorderWidth = 4;
                sires.XValueType = ChartValueType.DateTime;
                sires.LegendText = name;
                chartCurrency.Series.Add(sires);
                chartCurrency.Legends.Add(new Legend(name));
            } else
            {
                var sires = chartCurrency.Series[name];
                sires.Points.AddXY(DateTime.Now, price);
            }
        }
    }
}
