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
            newAccount.Id = Accounts.Count + 2;
            Accounts.Add(newAccount);
            return Ok(Accounts);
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

            return Ok();
        }
    }
}