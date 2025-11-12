using System;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Mvc;
using MyApiProject.Models;

namespace MyApiProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BankController : ControllerBase
    {
        private static List<Bank> Accounts = new List<Bank>();

        //IACtionResult = interface that represents the result of an action method in a controller
        [HttpGet]
        public IActionResult GetAccounts()
        {
            return Ok(Accounts);
        }

        [HttpPost]
        public IActionResult AddAccount([FromBody] Bank newAccount)
        {

            //VALIDATION WILL BE DONE WHEN USER ADDS ACCOUNT SO OBVIOUSLY IN POST
            if (string.IsNullOrWhiteSpace(newAccount.AccountNumber) || newAccount.AccountNumber.Length < 8)
                return BadRequest(new { message = "Invalid account number format." });

            //check for duplicates
            //checks if any item in that list has the same AccountNumber as the new one.
            var existing = Accounts.FirstOrDefault(a => a.AccountNumber == newAccount.AccountNumber);
            if (existing != null)
            //returns conflict response meaning response couldnt be completed
                return Conflict(new { message = "Account already exists." });

            //external validation
            if (newAccount.BankName != "ABSA" && newAccount.BankName != "FNB" && newAccount.BankName != "Nedbank")
                return BadRequest(new { messahe = "Unkown bank name." });

            //Passed all checks
            newAccount.Id = Accounts.Count + 1;
            Accounts.Add(newAccount);

            return Ok(new { message = "Account validated and added successfully.", newAccount });
            
            // newAccount.Id = Accounts.Count + 1;
            // Accounts.Add(newAccount);
            // return Ok(newAccount);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAccount(int id)
        {
            var existingAcc = Accounts.FirstOrDefault(a => a.Id == id);
            if (existingAcc == null) return NotFound();

            Accounts.Remove(existingAcc);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult EditAccount(int id, [FromBody] Bank updatedAcc)
        {
            var existingAcc = Accounts.FirstOrDefault(a => a.Id == id);
            if (existingAcc == null) return NotFound();

            existingAcc.AccountNumber = updatedAcc.AccountNumber;
            existingAcc.BankName = updatedAcc.BankName;
            existingAcc.Balance = updatedAcc.Balance;

            return Ok(existingAcc);
        }
    }
}