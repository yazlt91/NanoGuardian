using System;
using System.IO;
using NanoGuardian.Contracts;

namespace NanoGuardian.Services
{
    public class NotificadorLogLocal : INotificador
    {
        private readonly string _rutaArchivo;

        public NotificadorLogLocal(string rutaArchivo = "registro_caidas.txt")
        {
            _rutaArchivo = rutaArchivo;
        }

        public void Enviar(string mensaje)
        {
            Console.WriteLine("Abriendo archivo local...");
            File.AppendAllText(_rutaArchivo, mensaje + Environment.NewLine);
        }
    }
}