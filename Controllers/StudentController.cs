using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using B3.Models;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace B3.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> _registeredStudents = new List<Student>();
        private readonly IWebHostEnvironment _env;

        // Tiêm IWebHostEnvironment để truy xuất các file .html tĩnh từ thư mục gốc
        public StudentController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Lấy trực tiếp file Index.html và trả về client
            var filePath = Path.Combine(_env.ContentRootPath, "Index.html");
            return PhysicalFile(filePath, "text/html");
        }

        [HttpPost]
        public IActionResult ShowKQ(Student student)
        {
            if (ModelState.IsValid)
            {
                // Xử lý logic trên ASP.NET Core
                _registeredStudents.Add(student);
                int count = _registeredStudents.Count(s => s.ChuyenNganh == student.ChuyenNganh);

                // Đọc file ShowKQ.html và xem nó như một template
                var filePath = Path.Combine(_env.ContentRootPath, "ShowKQ.html");
                if (System.IO.File.Exists(filePath))
                {
                    string htmlContent = System.IO.File.ReadAllText(filePath);

                    // Trộn dữ liệu từ Server C# vào HTML Template
                    htmlContent = htmlContent.Replace("{{MSSV}}", student.MSSV ?? "");
                    htmlContent = htmlContent.Replace("{{HoTen}}", student.HoTen ?? "");
                    htmlContent = htmlContent.Replace("{{ChuyenNganh}}", student.ChuyenNganh ?? "");
                    htmlContent = htmlContent.Replace("{{Count}}", count.ToString());

                    // Trả HTML đã ghép dữ liệu về cho trình duyệt
                    return Content(htmlContent, "text/html");
                }
            }
            
            // Nếu lỗi, trả về trang Index.html ban đầu
            var indexFilePath = Path.Combine(_env.ContentRootPath, "Index.html");
            return PhysicalFile(indexFilePath, "text/html");
        }
    }
}
