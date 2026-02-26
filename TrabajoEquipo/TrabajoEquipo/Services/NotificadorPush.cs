using System;
using NanoGuardian.Contracts;

namespace NanoGuardian.Services
{
    public class NotificadorPush : INotificador
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine("Conectando al servidor WiFi...");
            Console.WriteLine($"Enviando Push Notification a la App: {mensaje}");
        }
    }
}