using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebSocketTask
{
    public partial class AverageForm : Form
    {
        public AverageForm()
        {
            InitializeComponent();
            StartServer();
            StartExternalClient();
        }
        private List<WebSocket> serverClients = new List<WebSocket>();
        private ClientWebSocket externalClient;
        private List<Currency> receivedCurrency = new List<Currency>();
        private int lastCount = 0;

        private void btnRecconect_Click(object sender, EventArgs e)
        {
            StartExternalClient();
        }
        
        private async void StartServer()
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/ws2/");
            listener.Start();

            _ = Task.Run(async () =>
            {
                while (true)
                {
                    Console.WriteLine($"[DEBUG] - {lastCount} < {receivedCurrency.Count}");
                    if (lastCount < receivedCurrency.Count)
                    {
                        List<Currency> averageCurrency = new List<Currency>();
                        averageCurrency.AddRange(receivedCurrency
                            .GroupBy(c => c.CurrencyName)
                            .Select(g => new Currency(g.Key, g.Average(x => x.CurrencyPrice))));
                        string json = JsonConvert.SerializeObject(averageCurrency);
                        var msg = Encoding.UTF8.GetBytes(json);
                        lock (serverClients)
                        {
                            foreach (var ws in serverClients.ToArray())
                            {
                                if (ws.State == WebSocketState.Open)
                                {
                                    ws.SendAsync(new ArraySegment<byte>(msg), WebSocketMessageType.Text, true, CancellationToken.None);

                                    Console.WriteLine($"[WSS2] - Sending message: {msg}");
                                    lastCount = receivedCurrency.Count;
                                }
                            }
                        }
                    }
                    await Task.Delay(1000);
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
            Uri target = new Uri("ws://localhost:8080/ws/");

            try
            {
                await externalClient.ConnectAsync(target, CancellationToken.None);
                _ = Task.Run(ReceiveLoop);
                UpdateClientStatus();
            }
            catch (Exception ex)
            {
                Invoke(new Action(() => Console.WriteLine("Client2 error: " + ex.Message)));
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
                    Console.WriteLine("Client2 got: " + msg);
                    lock (receivedCurrency) receivedCurrency.AddRange(JsonConvert.DeserializeObject<List<Currency>>(msg));
                }
            }
        }

        private void UpdateClientStatus()
        {
            Invoke(new Action(() =>
            {
                this.radioConection.Checked = externalClient.State.Equals(WebSocketState.Open);
            }));
        }
    }
}

