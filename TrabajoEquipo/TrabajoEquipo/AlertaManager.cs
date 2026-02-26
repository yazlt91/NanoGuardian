using System.Collections.Generic;
using NanoGuardian.Contracts;
using NanoGuardian.Services;

namespace NanoGuardian.Legacy
{
    // Fachada compatible con el código anterior (misma firma pública)
    public class AlertaManager
    {
        private readonly ProcesadorAlertas _procesador;

        public AlertaManager()
        {
            var formateador = new FormateadorAlerta();

            List<INotificador> notificadores = new List<INotificador>
            {
                new NotificadorPush(),
                new NotificadorLogLocal("registro_caidas.txt")
            };

            _procesador = new ProcesadorAlertas(notificadores, formateador);
        }

        public void ProcesarCaida(string paciente, double fuerzaImpactoG)
        {
            _procesador.ProcesarCaida(paciente, fuerzaImpactoG);
        }
    }
}