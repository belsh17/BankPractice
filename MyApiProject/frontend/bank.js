document.addEventListener("DOMContentLoaded", function() {

    const addBtn = document.getElementById("add-btn");
    const accountsList = document.querySelector("ul");

    //JSON returned from C# uses the same property names as the model
    function LoadAccounts(){
        fetch("http://localhost:5066/bank")
            .then(response => response.json())
            .then(data => {
                accountsList.innerHTML ="";
                data.forEach(account => {
                    const li = document.createElement("li");
                    //JSON returned from C# uses the same property names as the model so should be same as model here but JSON uses camelcase so change it to that
                    li.textContent = `Bank Name: ${ account.bankName } - Acccount Number: ${ account.accountNumber } - Balance: ${ account.balance }`;

                    const deleteBtn = document.createElement("button");
                    deleteBtn.textContent = "Delete";

                    const editBtn = document.createElement("button");
                    editBtn.textContent = "Edit";

                    li.appendChild(deleteBtn);
                    li.appendChild(editBtn);
                    accountsList.append(li);

                    //DELETE functionality
                    deleteBtn.addEventListener("click", () => {
                        fetch(`http://localhost:5066/bank/${account.id}`, {
                            method: "DELETE"
                        })
                            .then(() => LoadAccounts())
                            .catch(error => console.error("Could not delete account:", error))
                    });

                    //EDIT functionality
                    editBtn.addEventListener("click", () => {

                        const newBankName = prompt("Enter new bank name", account.bankName);
                        const newAccNum = prompt("Enter new account number", account.accountNumber);
                        const newBalance = parseFloat(prompt("Enter new balance", account.balance));

                        const updatedAcc = {
                            bankName: newBankName,
                            accountNumber: newAccNum,
                            balance: newBalance
                        };

                        fetch(`http://localhost:5066/bank/${account.id}`,{
                            method: "PUT",
                            headers: { "Content-Type" : "application/json" },
                            body: JSON.stringify(updatedAcc)
                        })
                        .then(() => LoadAccounts()) 
                        .catch(error => console.error("Could not edit account", error))
                    });
                });
            });
    }

    //ADD functionality
    addBtn.addEventListener("click", () => {
        const bankName = document.getElementById("bank-name").value.trim();
        const accNum = document.getElementById("account-num").value.trim();
        const balance = document.getElementById("balance").value.trim();

        //JSON returned from C# uses the same property names as the model
        //so left must be same as model
        const addedAcc = {
            bankName: bankName,
            accountNumber: accNum,
            balance: parseFloat(balance)
        };

        fetch("http://localhost:5066/bank", {
            method: "POST",
            headers: { "Content-Type" : "application/json"},
            body: JSON.stringify(addedAcc)
        })
        .then(async response => {
            //frontend validation messages
            if(!response.ok){
                //backend returned 400,409,500
                const errorData = await response.json().catch(() => null);
                let message = "Something went wrong.";

                if(response.status === 400) //bad request
                    message = errorData?.message || "Validation failed - check your input.";
                else if(response.status === 409) //conflict error
                    message = errorData?.message || "Account already exists.";
                else if (response.status === 500)
                    message = "Server error - please try again later";

                alert(message);
                throw new Error(message);
            }

            console.log("Added account:", addedAcc);
            document.getElementById("bank-name").value = "";
            document.getElementById("account-num").value = "";
            document.getElementById("balance").value = "";
            LoadAccounts();
        })        
        .catch(err => console.error("Error adding account:", err));
    });
    LoadAccounts();
})