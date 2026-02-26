using System.Collections.Generic;
using NanoGuardian.Contracts;

namespace NanoGuardian.Services
{
    public class ProcesadorAlertas
    {
        private readonly IEnumerable<INotificador> _notificadores;
        private readonly FormateadorAlerta _formateador;

        public ProcesadorAlertas(IEnumerable<INotificador> notificadores, FormateadorAlerta formateador)
        {
            _notificadores = notificadores;
            _formateador = formateador;
        }

        public void ProcesarCaida(string paciente, double fuerzaImpactoG)
        {
            string mensaje = _formateador.FormatearCaida(paciente, fuerzaImpactoG);

            foreach (var notificador in _notificadores)
            {
                notificador.Enviar(mensaje);
            }
        }
    }
}