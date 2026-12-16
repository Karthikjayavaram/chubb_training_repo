import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
export interface postModel{
  userId : number ;
  id : number ;
  title : string ;
  body : string ;
}
@Service()
export class PostService {

     private http = inject(HttpClient);

     private apiUrl = 'https://jsonplaceholder.typicode.com/posts';

     getPosts(){
         return this.http.get<postModel[]>(this.apiUrl);
     }

     getPostById(id : number){
        return this.http.get<postModel>(`${this.apiUrl}/${id}`);
     }

     addPost(post : Omit<postModel,'id'>){
         return this.http.post<postModel>(this.apiUrl,post);
     }
     updatePost(id : number , post : postModel){
        return this.http.put<postModel>(`${this.apiUrl}/${id}`,post);
     }
     patchPost(id:number,post:Partial<postModel>){
       return this.http.patch<postModel>(`${this.apiUrl}/${id}`,post);
     }
     deletePost(id:number){
        return this.http.delete<postModel>(`${this.apiUrl}/${id}`);
     }
}
