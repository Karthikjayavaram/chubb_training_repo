import { Component , signal} from '@angular/core';
import { PostService,postModel} from '../post-service';
import { inject } from '@angular/core';
@Component({
  imports: [],
  selector: 'app-post-management',
  styleUrl: './post-management.css',
  templateUrl: './post-management.html',
})
export class PostManagement {
    
      postService = inject(PostService);

      posts = signal<postModel[]>([]);

      message = signal('');

      loadPosts(){
         this.postService.getPosts().subscribe({
            next: data => {
                this.posts.set(data);
                this.message.set('user loaded');
            }
         });
      }

      getPost(id : number){
          this.postService.getPostById(id).subscribe({
            next: data => {
               console.log(data);
               this.message.set('User found'+data.title);
          },

          error: err => {
              console.log(err);
        this.message.set('Post could not be retrieved');
          }
        });
      }

      addPost() {

    let newPost = {
      userId : 1 ,
      title : "aasas",
      body : "aasas",
    };

    this.postService.addPost(newPost).subscribe({

      next: data => {

        console.log('Created:', data);

        this.posts.update(oldUsers => [
          ...oldUsers.filter(u => u.userId !== data.userId),
          data
        ]);

        this.message.set('Post created successfully');

      },

      error: err => console.log(err)

    });

  }

  updatePost(post:postModel){
        let updatedTitle = {
           ...post,
           body : 'updated body'
        };
        this.postService.updatePost(post.id,updatedTitle)
        .subscribe({
              next: data => {
                 this.posts.update(
                   oldPosts => [
                       ...oldPosts.filter( p => p.id !== data.id),
                       data
                   ]
                 );
              }
        });
  }

  updateTitle(id:number){

        this.postService.patchPost(id,{
            title : "Updated title"
        }).
        subscribe({
           next: data =>{
               this.posts.update(
                    oldPosts => oldPosts.map( p => p.id === id ? data : p)
               );
               this.message.set("title updated successfully");
           },
           
        });
  }



  deletePost(id:number){
       this.postService.deletePost(id).
       subscribe({
        next : data => {
            console.log('Deleetd',data)
            this.posts.update(
                oldPosts => oldPosts.filter(p => p.id! == id)
            );
            this.message.set('Post Deleted Successfully')
                  }
       });
  }




}
