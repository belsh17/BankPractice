using Xunit;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using MyApiProject.Controllers;
using MyApiProject.Models;


namespace MyApiProject.Tests;

public class UnitTest1
{
    //post test
    [Fact]
    public void AddAccount_ValidAccount_ReturnsOk()
    {
        //ARRANGE
        //testing bank controller
        var controller = new BankController();
        //create fake account to test if controller works
        var account = new Bank { 
            BankName = "ABSA", 
            AccountNumber = "12345678", 
            Balance = 1000m
        };

        //ACT
        //this method is from controller
        var result = controller.AddAccount(account);

        //ASSERT
        Assert.IsType<OkObjectResult>(result);
    }

    //get test
    [Fact]
    public void GetAccounts_AllAccounts_ReturnOk()
    {
        var controller = new BankController();
        
        var result = controller.GetAccounts();

        var okResult = Assert.IsType<OkObjectResult>(result); //check if its okay
        var accounts = Assert.IsType<List<Bank>>(okResult.Value); //checks returned value type
        Assert.NotNull(accounts); //check its not null
    }

    [Fact]
    public void EditAccount_ExistingAcc_ReturnOk()
    {
        //ARRANGE
        var controller = new BankController();

        //add test account first
        var account = new Bank
        {
            BankName = "ABSA",
            AccountNumber = "12547896",
            Balance = 1000m
        };

        controller.AddAccount(account);
        int idToEdit = account.Id;

        //add updated values
        var updatedAccount = new Bank
        {
            BankName = "FNB",
            AccountNumber = "78945632",
            Balance = 2000m
        };

        //ACT
        var result = controller.EditAccount(idToEdit, updatedAccount);

        //ASSERT
        var okResult = Assert.IsType<OkObjectResult>(result);
        var editedAccount = Assert.IsType<Bank>(okResult.Value);
        Assert.Equal("FNB", editedAccount.BankName);
        Assert.Equal("87654321", editedAccount.AccountNumber);
        Assert.Equal(2000m, editedAccount.Balance);

    }

    [Fact]
    public void EditAccount_NonExistingAccount_ReturnsNotFound()
    {
        // Arrange
        var controller = new BankController();

        var updatedAccount = new Bank
        {
            BankName = "FNB",
            AccountNumber = "87654321",
            Balance = 2000m
        };

        // Act
        var result = controller.EditAccount(999, updatedAccount); // 999 does not exist

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    //delete method test
    [Fact]
    public void DeleteAccount_ExistingAccount_ReturnsOkAndNewList()
    {
        var controller = new BankController();

        var account = new Bank
        {
            BankName = " ABSA",
            AccountNumber = "12365478",
            Balance = 1000m
        };

        var existing = controller.AddAccount(account);
        Assert.NotNull(existing); // make sure add worked

        // Extract the added account from the OkObjectResult
        var addedAccount = existing.Value as Bank;
        Assert.NotNull(addedAccount); // safety check

        int existingId = addedAccount.Id;

        var result = controller.DeleteAccount(existingId);

        var okayResult = Assert.IsType<OkObjectResult>(result);
        // Assert: account no longer exists in controller list
        var accountsList = controller.GetAccounts() as OkObjectResult;
        var remainingAccounts = accountsList.Value as List<Bank>;
        Assert.DoesNotContain(remainingAccounts, a => a.Id == existingId);
        
    }
}
