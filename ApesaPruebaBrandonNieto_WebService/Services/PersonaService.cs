using ApesaPruebaBrandonNieto_WebService.Interfaces;
using System;
using System.Globalization;
using System.Text;

namespace ApesaPruebaBrandonNieto_WebService.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly string _filePath;

        public PersonaService()
        {
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Personas.txt");
        }

        public async Task GuardarPersona(PersonDto persona)
        {
            if (string.IsNullOrWhiteSpace(persona.Nombre))
                throw new ArgumentException("El nombre completo no puede estar vacío.");


            if (!DateTime.TryParseExact(persona.FechaNacimiento, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
            {
                throw new ArgumentException("La fecha es o tiene un formato invalido (ejemplo: 26-02-2026).");
            }

            if (fecha.Date > DateTime.Today)
                throw new ArgumentException("La fecha no puede ser mayor al día de hoy.");

            if (string.IsNullOrWhiteSpace(persona.Email))
                throw new ArgumentException("El email no puede estar vacío.");


            string nota =
                $"Nombre: {persona.Nombre}\n" +
                $"Cumpleaños: {persona.FechaNacimiento.ToString()}\n" +
                $"Email: {persona.Email}\n" +
                $"--------------------------\n";

            await File.AppendAllTextAsync(_filePath, nota, Encoding.UTF8);
        }
    }
}
