using ProyectoFinal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace ProyectoFinal.Controllers
{
    public class CitasController : Controller
    {
        private SpaDbContext db = new SpaDbContext();

        // Método privado para calcular duración
        private void CalcularDuracionServicio(Cita cita)
        {
            var servicio = db.Servicios.FirstOrDefault(s => s.ServicioID == cita.ServicioId);
            if (servicio != null)
            {
                cita.DuracionMinutos = servicio.DuracionMinutos;
            }
        }

        // GET: Citas
        public ActionResult Index()
        {
            var citas = db.Citas
                          .Include(c => c.Paciente)
                          .Include(c => c.Servicio)
                          .Include(c => c.Terapeuta);
            return View(citas.ToList());
        }

        // EXPORTAR CSV
        public ActionResult ExportarCsv()
        {
            var citas = db.Citas
                          .Include(c => c.Paciente)
                          .Include(c => c.Servicio)
                          .Include(c => c.Terapeuta)
                          .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("Id,Paciente,Servicio,Terapeuta,Fecha,Hora,Duracion");

            foreach (var cita in citas)
            {
                var linea = string.Format("{0},{1},{2},{3},{4},{5},{6}",
                    cita.CitaId,
                    cita.Paciente.Nombre,
                    cita.Servicio.Nombre,
                    cita.Terapeuta.Nombre,
                    cita.Fecha.ToString("yyyy-MM-dd"),
                    cita.Hora.ToString(@"hh\:mm"),
                    cita.DuracionMinutos);

                sb.AppendLine(linea);
            }

            byte[] buffer = Encoding.UTF8.GetBytes(sb.ToString());
            return File(buffer, "text/csv", "Citas.csv");
        }

        // GET: Citas/Create
        public ActionResult Create()
        {
            ViewBag.PacienteId = new SelectList(db.Pacientes, "PacienteId", "Nombre");
            ViewBag.ServicioId = new SelectList(db.Servicios, "ServicioId", "Nombre");
            ViewBag.TerapeutaId = new SelectList(db.Terapeutas, "TerapeutaId", "Nombre");

            return View();
        }

        public JsonResult GetDuracion(int id)
        {
            var duracion = db.Servicios
                             .Where(s => s.ServicioID == id)
                             .Select(s => s.DuracionMinutos)
                             .FirstOrDefault();
            return Json(duracion, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Cita cita)
        {
            if (ModelState.IsValid)
            {
                CalcularDuracionServicio(cita);

                db.Citas.Add(cita);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.PacienteId = new SelectList(db.Pacientes, "PacienteId", "Nombre", cita.PacienteId);
            ViewBag.ServicioId = new SelectList(db.Servicios, "ServicioId", "Nombre", cita.ServicioId);
            ViewBag.TerapeutaId = new SelectList(db.Terapeutas, "TerapeutaId", "Nombre", cita.TerapeutaId);

            return View(cita);
        }
    }
}

