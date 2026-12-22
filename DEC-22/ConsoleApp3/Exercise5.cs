using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Exercise5
    {

    }
    

interface IFileStorage
    {
        void Save(string fileName);
        void Delete(string fileName);
    }

  
    class LocalFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in Local Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from Local Storage");
        }
    }


    class AzureFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in Azure Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from Azure Storage");
        }
    }


    class AwsFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in AWS Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from AWS Storage");
        }
    }

 
    class FileManager
    {
        
        public void Upload(IFileStorage storage, string fileName)
        {
            storage.Save(fileName);
        }

       
        public void Upload(IFileStorage storage, string[] fileNames)
        {
            foreach (string fileName in fileNames)
            {
                storage.Save(fileName);
            }
        }
    }

   


}
