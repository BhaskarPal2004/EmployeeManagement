using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using ClosedXML.Excel;
using System.IO;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor to initialize _context
        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // Employee List
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // Open Create Page
        public IActionResult Create()
        {
            return View();
        }

        // Export PDF
        public IActionResult ExportPDF()
        {
            var employees = _context.Employees.ToList();
            return new ViewAsPdf("PDFView", employees);
        }

        // Export Excel
        public IActionResult ExportExcel()
        {
            var employees = _context.Employees.ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Employees");

                worksheet.Cell(1, 1).Value = "Name";
                worksheet.Cell(1, 2).Value = "Email";
                worksheet.Cell(1, 3).Value = "City";
                worksheet.Cell(1, 4).Value = "Designation";

                int row = 2;

                foreach (var emp in employees)
                {
                    worksheet.Cell(row, 1).Value = emp.Name;
                    worksheet.Cell(row, 2).Value = emp.Email;
                    worksheet.Cell(row, 3).Value = emp.City;          
                    worksheet.Cell(row, 4).Value = emp.Designation;   
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Employees.xlsx"
                    );
                }
            }
        }


        // Save Employee
        [HttpPost]
        public IActionResult Create(Employee model)
        {
            var keys = ModelState.Keys
        .Where(k => k.StartsWith("FamilyMembers"))
        .ToList();

            foreach (var key in keys)
            {
                ModelState.Remove(key);
            }

            bool emailExists = _context.Employees
                .Any(e => e.Email == model.Email && e.Id != model.Id);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email is already in use.");
            }

            bool contactExists = _context.Employees
                .Any(e => e.ContactNo == model.ContactNo && e.Id != model.Id);

            if (contactExists)
            {
                ModelState.AddModelError("ContactNo", "This contact number is already in use.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Id == 0)
            {
                _context.Employees.Add(model);
            }
            else
            {
                var existingEmployee = _context.Employees
                    .Include(e => e.FamilyMembers)
                    .FirstOrDefault(e => e.Id == model.Id);

                if (existingEmployee != null)
                {
                    _context.Entry(existingEmployee).CurrentValues.SetValues(model);

                    existingEmployee.FamilyMembers.Clear();

                    foreach (var member in model.FamilyMembers)
                    {
                        if (!string.IsNullOrWhiteSpace(member.Name))
                        {
                            existingEmployee.FamilyMembers.Add(member);
                        }
                    }
                }
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //Delete record
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees
                .Include(e => e.FamilyMembers)
                .FirstOrDefault(e => e.Id == id);

            if (emp != null)
            {
                if (emp.FamilyMembers != null && emp.FamilyMembers.Any())
                {
                    _context.FamilyMembers.RemoveRange(emp.FamilyMembers);
                }

                _context.Employees.Remove(emp);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var emp = _context.Employees
                .Include(e => e.FamilyMembers)
                .FirstOrDefault(e => e.Id == id);

            return View("Create", emp);
        }
    }
}