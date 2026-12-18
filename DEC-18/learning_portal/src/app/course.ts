import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class Course {
     
    courses = [
         {
            id : 101 ,
            course : "Angular Fundamentals",
            category : "development",
            duration :"40 hours",
            fee : "5000"
         },
         {
            id : 102 ,
            course : "React Fundamentals",
            category : "cloud",
            duration :"35 hours",
            fee : "4500"
         },
         {
            id : 103 ,
            course : "Vue Fundamentals",
            category : "cloud",
            duration :"30 hours",
            fee : "4000"
         },
         {
            id : 104 ,
            course : "Node.js Fundamentals",
            category : "development",
            duration :"45 hours",
            fee : "5500"
         },
         {
            id : 105 ,
            course : "Python Fundamentals",
            category : "database",
            duration :"50 hours",
            fee : "6000"
         },
         {
            id : 106 ,
            course : "Java Fundamentals",
            category : "database",
            duration :"40 hours",
            fee : "5000"
         }
    ]
}
