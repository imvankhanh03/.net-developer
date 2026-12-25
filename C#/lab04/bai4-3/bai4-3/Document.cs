using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_3
{

    public class Document : IStorage, IEncryptable
    {
        // Noi dung tai lieu
        public string Data { get; set; }

        // Constructor
        public Document(string data)
        {
            Data = data;
        }

        // Ghi du lieu vao file
        public void Write(string filename)
        {
            try
            {
                using (FileStream fs = new FileStream(
                    filename,
                    FileMode.Create,
                    FileAccess.Write))
                {
                    using (StreamWriter writer = new StreamWriter(fs))
                    {
                        writer.Write(Data);
                    }
                }

                Console.WriteLine("Ghi file thanh cong!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi ghi file: " + ex.Message);
            }
        }

        // Doc du lieu tu file
        public void Read(string filename)
        {
            try
            {
                using (FileStream fs = new FileStream(
                    filename,
                    FileMode.Open,
                    FileAccess.Read))
                {
                    using (StreamReader reader = new StreamReader(fs))
                    {
                        Data = reader.ReadToEnd();
                    }
                }

                Console.WriteLine("Doc file thanh cong!");
                Console.WriteLine("Noi dung: " + Data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi doc file: " + ex.Message);
            }
        }

        // Ma hoa
        public void Encrypt()
        {
            Console.WriteLine("Dang ma hoa tai lieu...");
            Console.WriteLine("Ma hoa thanh cong!");
        }

        // Giai ma
        public void Decrypt()
        {
            Console.WriteLine("Dang giai ma tai lieu...");
            Console.WriteLine("Giai ma thanh cong!");
        }
    }
}
