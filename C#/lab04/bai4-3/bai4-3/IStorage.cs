namespace bai4_3
{
    public interface IStorage
    {
        string Data { get; set; }

        void Read(string filename);

        void Write(string filename);
    }
}