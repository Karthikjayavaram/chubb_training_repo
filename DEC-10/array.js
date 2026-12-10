const arr = [1,2,3,4,5];

for(let i = 0; i<arr.length ; i+=1){
    if(arr[i]%2==0){
        console.log(arr[i] + " is even");
    }
    else{
        console.log(arr[i] + " is odd");
    }
}