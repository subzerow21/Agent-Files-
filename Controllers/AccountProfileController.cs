using Microsoft.AspNetCore.Mvc;
using NextHorizon.Services; 
using NextHorizon.Models;
using System.Text;

namespace NextHorizon.Controllers
{
    public class AccountProfileController : Controller
    {
        private readonly OrderService _orderService;

        // The system automatically provides the service here
        public AccountProfileController(OrderService orderService)
        {
            _orderService = orderService;
        }

        public IActionResult ProfileView()
        {
            return View();
        }

        public IActionResult UpdateProfile()
        {
            return View();
        }

        public IActionResult UploadActivity()
        {
            return View();
        }

        public IActionResult ShippingAddress()
        {
            return View();
        }

        public IActionResult PaymentMethods()
        {
            return View();
        }


        public IActionResult MyPurchases()
        {
            // Get the list from your new Service
            var orders = _orderService.GetUserPurchases();

            // Send that list to the MyPurchases.cshtml view
            return View(orders);
        }

        [HttpGet]
        public IActionResult DownloadResolvedTicketsReport()
        {
            var csv = new StringBuilder();
            csv.AppendLine("Period,ResolvedTickets");
            csv.AppendLine($"Day ({DateTime.Now:yyyy-MM-dd}),12");
            csv.AppendLine($"Month ({DateTime.Now:yyyy-MM}),267");
            csv.AppendLine($"Year ({DateTime.Now:yyyy}),3021");

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "application/vnd.ms-excel", $"ResolvedTicketReport_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
