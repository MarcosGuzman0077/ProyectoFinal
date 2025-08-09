using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ProyectoFinal.Models
{
    public class Cita
    {

        
        
            public int CitaId { get; set; }

            public int PacienteId { get; set; }
            public int ServicioId { get; set; }
            public int TerapeutaId { get; set; }
        public int DuracionMinutos { get; set; } 


        public DateTime Fecha { get; set; }
            public TimeSpan Hora { get; set; }

            // Relaciones de navegación
            public virtual Paciente Paciente { get; set; }
            public virtual Servicio Servicio { get; set; }
            public virtual Terapeuta Terapeuta { get; set; }
        


[NotMapped]
        public string TiempoRestante
        {
            get
            {
                DateTime fechaHoraCita = Fecha.Date + Hora;
                TimeSpan diferencia = fechaHoraCita - DateTime.Now;

                if (diferencia.TotalSeconds <= 0)
                {
                    return "La cita ya pasó";
                }

                int dias = diferencia.Days;
                int horas = diferencia.Hours;

                return $"{dias} días y {horas} horas restantes";
            }
}
    

[NotMapped]
public string Estado
{
    get
    {
        DateTime fechaHoraCita = Fecha.Date + Hora;
        DateTime fechaHoraFin = fechaHoraCita.AddMinutes(DuracionMinutos);
        DateTime ahora = DateTime.Now;

        if (ahora < fechaHoraCita)
        {
            return "Vigente";  // Aún no comienza
        }
        else if (ahora >= fechaHoraCita && ahora <= fechaHoraFin)
        {
            return "En proceso"; // Está en curso
        }
        else
        {
            return "Finalizado"; // Ya terminó
        }
    }
}
    }
}

