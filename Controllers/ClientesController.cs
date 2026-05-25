using ClientesWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ClientesWeb.Controllers
{
    public class ClientesController : Controller
    {
        // Simular base de datos
        private static List<ClienteModel> _lista_Clientes = new List<ClienteModel>()
        {
            new ClienteModel
            {
                id = 1,
                Nombres_Cliente = "Bryan Ariel",
                Apellidos = "Medina",
                Direccion = "Ambato",
                Telefono = "0995559884",
                Correo = "bryanmedinav28@gmail.com"
            },
   
        };

        // GET: Clientes
        public ActionResult Index()
        {
            return View(_lista_Clientes);
        }

        // GET: Clientes/Details/5
        public ActionResult Details(int id)
        {
            var cliente = _lista_Clientes.FirstOrDefault(c => c.id == id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // GET: Clientes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ClienteModel cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.id = _lista_Clientes.Count > 0
                    ? _lista_Clientes.Max(c => c.id) + 1 : 1;

                _lista_Clientes.Add(cliente);
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public ActionResult Edit(int id)
        {
            var cliente = _lista_Clientes.FirstOrDefault(c => c.id == id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ClienteModel cliente)
        {
            if (id != cliente.id)
                return BadRequest("El ID no coincide");

            var clienteExistente = _lista_Clientes.FirstOrDefault(c => c.id == id);
            if (clienteExistente == null)
                return NotFound();

            // Actualizar datos
            clienteExistente.Nombres_Cliente = cliente.Nombres_Cliente;
            clienteExistente.Apellidos = cliente.Apellidos;
            clienteExistente.Direccion = cliente.Direccion;
            clienteExistente.Telefono = cliente.Telefono;
            clienteExistente.Correo = cliente.Correo;

            return RedirectToAction(nameof(Index));
        }

        // GET: Clientes/Delete/5
        public ActionResult Delete(int id)
        {
            var cliente = _lista_Clientes.FirstOrDefault(c => c.id == id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var cliente = _lista_Clientes.FirstOrDefault(c => c.id == id);
            if (cliente == null) return NotFound();

            _lista_Clientes.Remove(cliente);
            return RedirectToAction(nameof(Index));
        }
    }
}