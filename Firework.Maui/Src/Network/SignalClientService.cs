using System.Net.NetworkInformation;
using System.Net.Sockets;
using Firework.Mobile.Abstraction.Network;
using Firework.Mobile.Abstraction.Services;
using Firework.Mobile.Models.Models.Instructions;
using Firework.Mobile.Models.Models.Results;
using Microsoft.AspNetCore.SignalR.Client;

namespace Firework.Maui.Network;

public class SignalClientService : IConnectionService
{
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);

    private readonly IConnectionHistoryService _connectionHistoryService;
    private readonly SemaphoreSlim _connectLock = new(1, 1);

    private HubConnection? _connection;
    private string? _connectedHost;

    public SignalClientService(IConnectionHistoryService connectionHistoryService)
    {
        _connectionHistoryService = connectionHistoryService;
    }

    public bool IsConnected()
    {
        return _connection?.State == HubConnectionState.Connected;
    }

    public async Task<bool> TryStartConnectionAsync(string host)
    {
        if (string.IsNullOrWhiteSpace(host))
            return false;

        string hostUrl = $"http://{host}/signal";

        if (!Uri.TryCreate(hostUrl, UriKind.Absolute, out _))
            return false;

        await _connectLock.WaitAsync();

        try
        {
            if (IsConnected() && _connectedHost == host)
                return true;

            // Старое соединение (в любом состоянии) закрываем, чтобы не висело два подключения
            await DisconnectInternalAsync();

            var connection = new HubConnectionBuilder()
                .WithUrl(hostUrl)
                .WithServerTimeout(TimeSpan.FromSeconds(30))
                .WithAutomaticReconnect()
                .Build();

            // Сразу запоминаем, чтобы при ошибке ниже DisconnectInternalAsync закрыл и это соединение
            _connection = connection;

            RegisterEndPoints(connection);

            Handshake? handshake;

            using (var cts = new CancellationTokenSource(ConnectTimeout))
            {
                await connection.StartAsync(cts.Token);
            }

            using (var cts = new CancellationTokenSource(ConnectTimeout))
            {
                handshake = await connection.InvokeAsync<Handshake>(
                    "InitializationConnection", CreateDeviceInfo(), cts.Token);
            }

            _connectedHost = host;

            if (handshake != null)
                _connectionHistoryService.AddOrUpdate(handshake.DeviceName, handshake.EndPoint);

            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);

            await DisconnectInternalAsync();
            return false;
        }
        finally
        {
            _connectLock.Release();
        }
    }

    public async Task DisconnectAsync()
    {
        await _connectLock.WaitAsync();

        try
        {
            await DisconnectInternalAsync();
        }
        finally
        {
            _connectLock.Release();
        }
    }

    public Task<List<InstructionResult>> SendCommandAsync(InstructionInfo command)
    {
        return SendCommandsAsync(new List<InstructionInfo> { command });
    }

    public async Task<List<InstructionResult>> SendCommandsAsync(List<InstructionInfo> commands)
    {
        var connection = _connection ?? throw new InvalidOperationException("Нет подключения к хосту");

        return await connection.InvokeAsync<List<InstructionResult>>("Command", commands);
    }

    private async Task DisconnectInternalAsync()
    {
        var connection = _connection;

        _connection = null;
        _connectedHost = null;

        if (connection == null)
            return;

        try
        {
            await connection.DisposeAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    private void RegisterEndPoints(HubConnection connection)
    {
        connection.On("GetInfo", [typeof(Handshake)], parameters =>
        {
            if (parameters.FirstOrDefault() is Handshake handshake)
                _connectionHistoryService.AddOrUpdate(handshake.DeviceName, handshake.EndPoint);

            return Task.FromResult(CreateDeviceInfo());
        });
    }

    private static DeviceInfoHandshake CreateDeviceInfo()
    {
        return new DeviceInfoHandshake
        {
            DeviceName = DeviceInfo.Name,
            Ip = GetLocalIpAddress(),
            Os = $"{DeviceInfo.Platform} ({DeviceInfo.Version})",
        };
    }

    private static string GetLocalIpAddress()
    {
        foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (networkInterface.OperationalStatus != OperationalStatus.Up)
                continue;

            foreach (var address in networkInterface.GetIPProperties().UnicastAddresses)
            {
                if (address.Address.AddressFamily == AddressFamily.InterNetwork)
                    return address.Address.ToString();
            }
        }

        return "Неизвестен";
    }

    public void Dispose()
    {
        _ = DisconnectAsync();
    }
}
