// function scope

function callCompany(){
    let companyName = "chubb";
 console.log(companyName);
}

callCompany();
console.log(companyName);

// we get reference error since the variable comapnyName is defined inside the function and is not accessible outside of it.