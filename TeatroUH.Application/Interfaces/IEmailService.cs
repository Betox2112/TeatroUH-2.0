using System.Collections.Generic;
using System.Threading.Tasks;

namespace TeatroUH.Application.Interfaces
{
    public interface IEmailService
    {
    
        Task EnviarConfirmacionCompra(string emailDestino, string nombreCliente, List<string> productos, decimal total);
    }
}