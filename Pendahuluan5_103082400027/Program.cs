using Pendahuluan5_103082400027;

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<string>("Radit");

        DataGeneric<string> data = new DataGeneric<string>("103082400027");
        data.PrintData();

    }
}