using System;

namespace NanoGuardian.Services
{
    public class FormateadorAlerta
    {
        public string FormatearCaida(string paciente, double fuerzaImpactoG)
        {
            return $"[ALERTA CRÍTICA] El paciente {paciente} ha sufrido una caída de {fuerzaImpactoG}G a las {DateTime.Now}.";
        }
    }
}