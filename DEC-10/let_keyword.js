let sal = 1000;

if(true){
    let sal = 2000;
    console.log("inside the block"+sal);
}

console.log("outside the block"+sal);

// let can redeclared and block scoped
// The variable inside the block does not affect the variable outside the block