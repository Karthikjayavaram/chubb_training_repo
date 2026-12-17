import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'fileSize',
})
export class FileSizePipe implements PipeTransform {
  transform(size : number ): string  {
     if(size < 1024 && size>=0 ){
        return size + ' B' ;
     } else if(size>=1024 && size<1048576){
      return (size / 1024) + ' KB';   
     }
     else if(size>=1048576 && size<1073741824){
       return (size / 1048576) + ' MB';
     }
     else if(size>=1073741824){
       return (size / 1073741824) + ' GB';
     }
    return 'size unknown';
  }
}
