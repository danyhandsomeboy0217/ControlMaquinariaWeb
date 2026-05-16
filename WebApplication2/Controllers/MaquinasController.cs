using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;
using QRCoder;
using Microsoft.AspNetCore.Http;

namespace WebApplication2.Controllers
{
    public class MaquinasController : Controller
    {
        private readonly AppDbContext _context;

        public MaquinasController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // QR GENERATOR
        // =========================
        private string GenerarQR(string texto)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();

            QRCodeData qrCodeData =
                qrGenerator.CreateQrCode(texto, QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qrCode =
                new PngByteQRCode(qrCodeData);

            byte[] qrCodeImage = qrCode.GetGraphic(20);

            string fileName = Guid.NewGuid().ToString() + ".png";

            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/qrs",
                fileName);

            System.IO.File.WriteAllBytes(path, qrCodeImage);

            return "/qrs/" + fileName;
        }

        // =========================
        // LISTA (PUBLICO)
        // =========================
        public IActionResult Index()
        {
            var maquinas = _context.Maquinas.ToList();
            return View(maquinas);
        }

        // =========================
        // CREAR (LOGIN REQUIRED)
        // =========================
        public IActionResult Crear()
        {
            if (HttpContext.Session.GetString("Usuario") == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        [HttpPost]
        public IActionResult Crear(Maquina maquina)
        {
            if (HttpContext.Session.GetString("Usuario") == null)
                return RedirectToAction("Index", "Login");

            _context.Maquinas.Add(maquina);
            _context.SaveChanges();

            // URL dinámica correcta (NO IP fija)
            string url = Url.Action(
                "Detalles",
                "Maquinas",
                new { id = maquina.Id },
                Request.Scheme);

            maquina.CodigoQR = GenerarQR(url);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // DETALLES (PUBLICO)
        // =========================
        public IActionResult Detalles(int id)
        {
            var maquina = _context.Maquinas.Find(id);

            if (maquina == null)
                return NotFound();

            var mantenimientos =
                _context.Mantenimientos
                .Where(x => x.MaquinaId == id)
                .OrderByDescending(x => x.Fecha)
                .ToList();

            ViewBag.Mantenimientos = mantenimientos;

            return View(maquina);
        }

        // =========================
        // EDITAR (LOGIN REQUIRED)
        // =========================
        public IActionResult Editar(int id)
        {
            if (HttpContext.Session.GetString("Usuario") == null)
                return RedirectToAction("Index", "Login");

            var maquina = _context.Maquinas.Find(id);

            if (maquina == null)
                return NotFound();

            return View(maquina);
        }

        [HttpPost]
        public IActionResult Editar(Maquina maquina)
        {
            if (HttpContext.Session.GetString("Usuario") == null)
                return RedirectToAction("Index", "Login");

            _context.Maquinas.Update(maquina);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // ELIMINAR (LOGIN REQUIRED)
        // =========================
        public IActionResult Eliminar(int id)
        {
            if (HttpContext.Session.GetString("Usuario") == null)
                return RedirectToAction("Index", "Login");

            var maquina = _context.Maquinas.Find(id);

            if (maquina == null)
                return NotFound();

            _context.Maquinas.Remove(maquina);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // MANTENIMIENTO (LOGIN REQUIRED)
        // =========================
        [HttpPost]
        public IActionResult AgregarMantenimiento(
            int maquinaId,
            string tecnico,
            string observacion)
        {
            if (HttpContext.Session.GetString("Usuario") == null)
                return RedirectToAction("Index", "Login");

            var mantenimiento = new Mantenimiento
            {
                MaquinaId = maquinaId,
                Fecha = DateTime.Now,
                Tecnico = tecnico,
                Observacion = observacion
            };

            _context.Mantenimientos.Add(mantenimiento);
            _context.SaveChanges();

            return RedirectToAction("Detalles", new { id = maquinaId });
        }
    }
}