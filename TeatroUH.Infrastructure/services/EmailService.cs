using TeatroUH.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TeatroUH.Infrastructure.services
{
    public class EmailService : IEmailService
    {
        public async Task EnviarConfirmacionCompra(string emailDestino, string nombreCliente, List<string> productos, decimal total)
        {
            // Aquí cumples los requisitos de la entrega del 24 de Feb:
            var fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            var listaDeProductos = string.Join(", ", productos);

            // Lógica para simular el envío
            Console.WriteLine($"Enviando correo a {emailDestino}...");
            Console.WriteLine($"Detalle: Compra el {fecha}, Items: {listaDeProductos}, Total: {total}");

            await Task.CompletedTask;
        }
    }
}